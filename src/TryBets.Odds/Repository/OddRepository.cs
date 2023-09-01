using TryBets.Odds.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Globalization;
using Azure;

namespace TryBets.Odds.Repository;

public class OddRepository : IOddRepository
{
    protected readonly ITryBetsContext _context;
    public OddRepository(ITryBetsContext context)
    {
        _context = context;
    }

    public Match Patch(int MatchId, int TeamId, string BetValue)
    {
        var match = _context.Matches.Where(m => m.MatchId == MatchId);
        if (match.Count() > 0 && match.First().MatchTeamAId == TeamId) {
            var response = new Match {
                MatchId = match.First().MatchId,
                MatchDate = match.First().MatchDate,
                MatchTeamAId = match.First().MatchTeamAId,
                MatchTeamBId = match.First().MatchTeamBId,
                MatchTeamAValue = match.First().MatchTeamAValue,
                MatchTeamBValue = match.First().MatchTeamBValue,
                MatchFinished = match.First().MatchFinished,
                MatchWinnerId = match.First().MatchWinnerId,
                MatchTeamA = match.First().MatchTeamA,
                MatchTeamB = match.First().MatchTeamB,
                Bets = match.First().Bets
            };
            return response;
        }
        throw new Exception();
    }
}