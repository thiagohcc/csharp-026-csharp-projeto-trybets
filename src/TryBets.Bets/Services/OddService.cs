using System.Net.Http;
namespace TryBets.Bets.Services;

public class OddService : IOddService
{
    private readonly HttpClient _client;
    public OddService(HttpClient client)
    {
        _client = client;
    }

    public async Task<object> UpdateOdd(int MatchId, int TeamId, decimal BetValue)
    {
        var resultEndPoint = await _client.GetAsync($"http://localhost:5504/{MatchId}/{TeamId}/{BetValue}");
        var match = await resultEndPoint.Content.ReadAsStringAsync();
        return match;
    }
}