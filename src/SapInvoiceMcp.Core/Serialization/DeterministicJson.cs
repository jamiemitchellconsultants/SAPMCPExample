using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using SapInvoiceMcp.Core.Contracts;

namespace SapInvoiceMcp.Core.Serialization;

public static class DeterministicJson
{
    private static readonly JsonSerializerOptions SerializerOptions = CreateOptions();

    public static string Serialize<T>(T value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return JsonSerializer.Serialize(value, SerializerOptions).ReplaceLineEndings("\n") + "\n";
    }

    public static T Deserialize<T>(string json)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(json);
        return JsonSerializer.Deserialize<T>(json, SerializerOptions)
            ?? throw new JsonException("JSON payload produced a null contract.");
    }

    public static string SerializeOntology(OntologySchemaDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);

        var normalized = new OntologySchemaDocument(
            document.SchemaVersion,
            document.Entities
                .OrderBy(entity => entity.Name, StringComparer.Ordinal)
                .Select(entity => new OntologyEntityDefinition(
                    entity.Name,
                    entity.Fields.OrderBy(field => field.Name, StringComparer.Ordinal))),
            document.Relationships.OrderBy(relationship => relationship.Name, StringComparer.Ordinal));

        return Serialize(normalized);
    }

    private static JsonSerializerOptions CreateOptions()
    {
        var resolver = new DefaultJsonTypeInfoResolver();
        resolver.Modifiers.Add(typeInfo =>
        {
            if (typeInfo.Kind != JsonTypeInfoKind.Object)
            {
                return;
            }

            var properties = typeInfo.Properties
                .OrderBy(property => property.Name, StringComparer.Ordinal)
                .ToArray();
            for (var index = 0; index < properties.Length; index++)
            {
                properties[index].Order = index;
            }
        });

        return new JsonSerializerOptions
        {
            Encoder = JavaScriptEncoder.Default,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            TypeInfoResolver = resolver,
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
            WriteIndented = true,
        };
    }
}
