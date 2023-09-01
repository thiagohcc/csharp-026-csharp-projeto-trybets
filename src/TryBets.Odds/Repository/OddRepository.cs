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
        var match = _context.Matches.Where(m => m.MatchId == MatchId).First();
        var team = _context.Teams.Where(t => t.TeamId == TeamId).First();

        var betValueCorrect = decimal.Parse(BetValue.Replace(",", "."));

        if (match == null || team == null )
        {
            throw new Exception();
        }
        if (match.MatchTeamAId != TeamId && match.MatchTeamBId != TeamId)
        {
            throw new Exception();
        }
        if (match.MatchTeamAId == TeamId)
        {
            match.MatchTeamAValue += betValueCorrect;
        }
        if (match.MatchTeamBId == TeamId)
        {
            match.MatchTeamBValue += betValueCorrect;
        }

        _context.Matches.Update(match);
        _context.SaveChanges();

        var response = new Match {
            MatchId = match.MatchId,
            MatchDate = match.MatchDate,
            MatchTeamAId = match.MatchTeamAId,
            MatchTeamBId = match.MatchTeamBId,
            MatchTeamAValue = match.MatchTeamAValue,
            MatchTeamBValue = match.MatchTeamBValue,
            MatchFinished = match.MatchFinished,
            MatchWinnerId = match.MatchWinnerId,
            MatchTeamA = null,
            MatchTeamB = null,
            Bets = null
        };
        return response;
    }
}