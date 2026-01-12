
using System.ComponentModel;
using ModelContextProtocol.Server;

/// <summary>
/// Sample MCP tools for demonstration purposes.
/// These tools can be invoked by MCP clients to perform various operations.
/// </summary>
using System.Net.Http;
using System.Threading.Tasks;

[McpServerToolType]
internal class SearchDarLocationsTool
{
    private static readonly HttpClient _httpClient = new HttpClient();

    [McpServerTool]
    [Description("Search DAR locations for autocomplete suggestions")]
    public async Task<string> GetDARLocation(
        [Description("List of the suggestion for query to return")] string query)
    {
        var url = $"https://api.dataforsyningen.dk/autocomplete?q={Uri.EscapeDataString(query)}&fuzzy=true&per_side=20";
        Console.WriteLine($"String query {query}");

        var response = await _httpClient.GetStringAsync(url);
        Console.WriteLine($"[DAR] Fetching URL: {url}");

        return response;
    }
}
