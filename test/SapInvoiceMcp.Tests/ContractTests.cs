using System.Reflection;
using System.Text.Json;
using SapInvoiceMcp.Core.Contracts;
using SapInvoiceMcp.Core.Serialization;

namespace SapInvoiceMcp.Tests;

public sealed class ContractTests
{
    [Fact]
    public void InvoiceIdentityUsesSupplierInvoiceAndFiscalYear()
    {
        var first = new SupplierInvoiceIdentity("5105600012", "2026");
        var same = new SupplierInvoiceIdentity("5105600012", "2026");
        var differentYear = new SupplierInvoiceIdentity("5105600012", "2027");

        Assert.Equal(first, same);
        Assert.NotEqual(first, differentYear);
    }

    [Fact]
    public void AccountingIdentityUsesAllFourStableComponents()
    {
        var first = new AccountingDocumentIdentity("1710", "2026", "1900000001", "001");
        var same = new AccountingDocumentIdentity("1710", "2026", "1900000001", "001");
        var differentItem = new AccountingDocumentIdentity("1710", "2026", "1900000001", "002");

        Assert.Equal(first, same);
        Assert.NotEqual(first, differentItem);
    }

    [Theory]
    [InlineData("usd")]
    [InlineData("EURO")]
    [InlineData("U1D")]
    [InlineData("")]
    public void CurrencyRejectsValuesOutsideTheClosedIsoShape(string currency)
    {
        Assert.ThrowsAny<ArgumentException>(() => new CurrencyAmount(12.34m, currency));
    }

    [Fact]
    public void CurrencyPreservesDecimalPrecision()
    {
        var value = new CurrencyAmount(1234567890.123456789m, "GBP");
        var roundTrip = DeterministicJson.Deserialize<CurrencyAmount>(
            DeterministicJson.Serialize(value));

        Assert.Equal(value, roundTrip);
        Assert.Equal(1234567890.123456789m, roundTrip.Amount);
    }

    [Fact]
    public void UnknownJsonFieldsAreRejected()
    {
        const string json = """
            {
              "amount": 12.34,
              "currency": "GBP",
              "baseUrl": "https://not-allowed.example"
            }
            """;

        Assert.Throws<JsonException>(() => DeterministicJson.Deserialize<CurrencyAmount>(json));
    }

    [Fact]
    public void DeterministicSerializationIsByteIdenticalAndOrdinal()
    {
        var schema = new OntologySchemaDocument(
            "1.0",
            [
                new OntologyEntityDefinition(
                    "SupplierInvoice",
                    [
                        new OntologyFieldDefinition("supplier", "string", true),
                        new OntologyFieldDefinition("fiscalYear", "string", true),
                    ]),
                new OntologyEntityDefinition(
                    "ClearingDocument",
                    [new OntologyFieldDefinition("accountingDocument", "string", true)]),
            ],
            [
                new OntologyRelationshipDefinition(
                    "invoice-cleared-by",
                    "SupplierInvoice",
                    "ClearingDocument"),
            ]);

        var first = DeterministicJson.SerializeOntology(schema);
        var second = DeterministicJson.SerializeOntology(schema);

        Assert.Equal(first, second);
        Assert.DoesNotContain("\r", first, StringComparison.Ordinal);
        Assert.True(
            first.IndexOf("\"entities\"", StringComparison.Ordinal)
            < first.IndexOf("\"relationships\"", StringComparison.Ordinal));
        Assert.True(
            first.IndexOf("ClearingDocument", StringComparison.Ordinal)
            < first.IndexOf("SupplierInvoice", StringComparison.Ordinal));
    }

    [Fact]
    public void PaidInvoiceRequiresPositiveClearingEvidence()
    {
        var clearingDocument =
            new AccountingDocumentIdentity("1710", "2026", "2000000010", "001");

        Assert.Throws<ArgumentException>(
            () => new ClearingEvidence(false, "2026-07-30", clearingDocument));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(32)]
    public void LookbackIsBounded(int days)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new RecentPaidInvoicesQuery(days));
    }

    [Fact]
    public void ContractsExposeNoGenericTransportCredentialOrCallerRoleFields()
    {
        string[] prohibitedFragments =
        [
            "baseurl",
            "destination",
            "serviceurl",
            "odatapath",
            "querystring",
            "httpmethod",
            "httpheader",
            "requestheader",
            "headers",
            "credential",
            "password",
            "secret",
            "accesstoken",
            "role",
            "extensiondata",
            "propertybag",
        ];

        var contractTypes = typeof(CurrencyAmount).Assembly
            .GetExportedTypes()
            .Where(type => type.Namespace == typeof(CurrencyAmount).Namespace);

        var exposedNames = contractTypes
            .SelectMany(type => type.GetProperties(BindingFlags.Instance | BindingFlags.Public))
            .Select(property => property.Name)
            .ToArray();

        foreach (var prohibited in prohibitedFragments)
        {
            Assert.DoesNotContain(
                exposedNames,
                name => name.Contains(prohibited, StringComparison.OrdinalIgnoreCase));
        }
    }

    [Fact]
    public void ContractsHaveNoMutablePublicPropertySetters()
    {
        var mutableProperties = typeof(CurrencyAmount).Assembly
            .GetExportedTypes()
            .Where(type => type.Namespace == typeof(CurrencyAmount).Namespace)
            .SelectMany(type => type.GetProperties(BindingFlags.Instance | BindingFlags.Public))
            .Where(property => property.SetMethod?.IsPublic == true)
            .ToArray();

        Assert.Empty(mutableProperties);
    }
}
