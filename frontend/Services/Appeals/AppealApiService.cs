using System.Globalization;
using insureflow_portal.Models.Appeals;
using insureflow_portal.Services.Api;

namespace insureflow_portal.Services.Appeals;

public sealed class AppealApiService(IApiClient apiClient)
    : IAppealApiService
{
    private const string BaseEndpoint = "api/v1/appeals";

    public async Task<List<AppealDto>?> GetAppealsAsync(
        string? search = null,
        string? status = null,
        Guid? denialExternalId = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var parameters = new List<string>();

        AddParameter(parameters, "search", search);
        AddParameter(parameters, "status", status);

        if (denialExternalId.HasValue &&
            denialExternalId.Value != Guid.Empty)
        {
            AddParameter(
                parameters,
                "denialExternalId",
                denialExternalId.Value.ToString());
        }

        AddParameter(parameters, "page",
            page.ToString(CultureInfo.InvariantCulture));

        AddParameter(parameters, "pageSize",
            pageSize.ToString(CultureInfo.InvariantCulture));

        var endpoint = parameters.Count == 0
            ? BaseEndpoint
            : $"{BaseEndpoint}?{string.Join("&", parameters)}";

        return await apiClient.GetAsync<List<AppealDto>>(
            endpoint,
            cancellationToken);
    }

    private static void AddParameter(
        ICollection<string> parameters,
        string name,
        string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return;

        parameters.Add(
            $"{Uri.EscapeDataString(name)}=" +
            $"{Uri.EscapeDataString(value.Trim())}");
    }
}
