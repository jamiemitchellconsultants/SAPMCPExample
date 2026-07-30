using System.Globalization;

namespace SapInvoiceMcp.Core.Contracts;

internal static class ContractGuards
{
    internal static string Required(string value, string parameterName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);
        return value;
    }

    internal static string Currency(string value)
    {
        Required(value, nameof(value));
        if (value.Length != 3 || value.Any(character => character is < 'A' or > 'Z'))
        {
            throw new ArgumentException(
                "Currency must be a three-letter uppercase ISO 4217 code.",
                nameof(value));
        }

        return value;
    }

    internal static string FiscalYear(string value)
    {
        Required(value, nameof(value));
        if (value.Length != 4 || !int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out _))
        {
            throw new ArgumentException("Fiscal year must contain exactly four digits.", nameof(value));
        }

        return value;
    }

    internal static IReadOnlyList<T> NonEmpty<T>(IEnumerable<T> values, string parameterName)
    {
        ArgumentNullException.ThrowIfNull(values, parameterName);
        var materialized = values.ToArray();
        if (materialized.Length == 0)
        {
            throw new ArgumentException("At least one item is required.", parameterName);
        }

        return Array.AsReadOnly(materialized);
    }
}
