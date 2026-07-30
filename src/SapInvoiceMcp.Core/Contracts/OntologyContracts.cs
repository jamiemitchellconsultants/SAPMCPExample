using System.Text.Json.Serialization;

namespace SapInvoiceMcp.Core.Contracts;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record OntologyFieldDefinition
{
    [JsonConstructor]
    public OntologyFieldDefinition(string name, string type, bool required)
    {
        Name = ContractGuards.Required(name, nameof(name));
        Type = ContractGuards.Required(type, nameof(type));
        Required = required;
    }

    public string Name { get; }

    public string Type { get; }

    public bool Required { get; }
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record OntologyEntityDefinition
{
    [JsonConstructor]
    public OntologyEntityDefinition(string name, IEnumerable<OntologyFieldDefinition> fields)
    {
        Name = ContractGuards.Required(name, nameof(name));
        Fields = ContractGuards.NonEmpty(fields, nameof(fields));
    }

    public string Name { get; }

    public IReadOnlyList<OntologyFieldDefinition> Fields { get; }
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record OntologyRelationshipDefinition
{
    [JsonConstructor]
    public OntologyRelationshipDefinition(string name, string fromEntity, string toEntity)
    {
        Name = ContractGuards.Required(name, nameof(name));
        FromEntity = ContractGuards.Required(fromEntity, nameof(fromEntity));
        ToEntity = ContractGuards.Required(toEntity, nameof(toEntity));
    }

    public string Name { get; }

    public string FromEntity { get; }

    public string ToEntity { get; }
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record OntologySchemaDocument
{
    [JsonConstructor]
    public OntologySchemaDocument(
        string schemaVersion,
        IEnumerable<OntologyEntityDefinition> entities,
        IEnumerable<OntologyRelationshipDefinition> relationships)
    {
        SchemaVersion = ContractGuards.Required(schemaVersion, nameof(schemaVersion));
        Entities = ContractGuards.NonEmpty(entities, nameof(entities));
        Relationships = ContractGuards.NonEmpty(relationships, nameof(relationships));
    }

    public string SchemaVersion { get; }

    public IReadOnlyList<OntologyEntityDefinition> Entities { get; }

    public IReadOnlyList<OntologyRelationshipDefinition> Relationships { get; }
}
