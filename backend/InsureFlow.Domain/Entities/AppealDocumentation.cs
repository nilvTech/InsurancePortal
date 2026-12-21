
using System.Text.Json;
using InsureFlow.Domain.Common;

namespace InsureFlow.Domain.Entities;

public sealed class AppealDocumentation : AuditableEntity
{
    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    private AppealDocumentation()
    {
    }

    public AppealDocumentation(
        long tenantId,
        long appealId,
        string documentTitle,
        string documentType,
        string? description = null,
        string? storageReference = null)
    {
        if (tenantId <= 0)
            throw new ArgumentOutOfRangeException(nameof(tenantId));

        if (appealId <= 0)
            throw new ArgumentOutOfRangeException(nameof(appealId));

        if (string.IsNullOrWhiteSpace(documentTitle))
            throw new ArgumentException(
                "Document title is required.",
                nameof(documentTitle));

        if (string.IsNullOrWhiteSpace(documentType))
            throw new ArgumentException(
                "Document type is required.",
                nameof(documentType));

        TenantId = tenantId;
        AppealId = appealId;

        DocumentType = documentType.Trim();

        DocumentText = JsonSerializer.Serialize(
            new DocumentationContent(
                documentTitle.Trim(),
                NormalizeOptionalText(description),
                NormalizeOptionalText(storageReference)),
            JsonOptions);

        CreatedAtUtc = DateTime.UtcNow;
    }

    public long TenantId { get; private set; }

    public long AppealId { get; private set; }

    public string DocumentType { get; private set; } = string.Empty;

    public string DocumentText { get; private set; } = string.Empty;

    public string DocumentTitle =>
        ReadContent().DocumentTitle;

    public string? Description =>
        ReadContent().Description;

    public string? StorageReference =>
        ReadContent().StorageReference;

    private DocumentationContent ReadContent()
    {
        try
        {
            return JsonSerializer.Deserialize<DocumentationContent>(
                DocumentText,
                JsonOptions)
                ?? new DocumentationContent(
                    DocumentText,
                    null,
                    null);
        }
        catch (JsonException)
        {
            // Supports older rows containing plain document text.
            return new DocumentationContent(
                DocumentText,
                null,
                null);
        }
    }

    private static string? NormalizeOptionalText(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }

    private sealed record DocumentationContent(
        string DocumentTitle,
        string? Description,
        string? StorageReference);
}
