// Services/PollStreamingService.cs
using System.Collections.Concurrent;
using System.Collections.ObjectModel;

namespace LivePollStreamMvc.Services;

public class PollStreamingService
{
    private readonly ConcurrentDictionary<string, int> _votes = new()
    {
        ["Candidate A"] = 0,
        ["Candidate B"] = 0,
        ["Candidate C"] = 0
    };
    private readonly ConcurrentQueue<string> _voteLog = new();
    private int _totalVotes = 0;

    public IReadOnlyDictionary<string, int> GetCurrentTotals() => _votes;

    public int GetTotalVotes() => _totalVotes;

    public string GetCurrentWinner()
    {
        return _votes.OrderByDescending(kvp => kvp.Value).First().Key;
    }

    public void CastVote(string candidate)
    {
        if (!_votes.ContainsKey(candidate))
            throw new ArgumentException("Invalid candidate");

        _votes.AddOrUpdate(candidate, 1, (_, v) => v + 1);
        Interlocked.Increment(ref _totalVotes);
        _voteLog.Enqueue($"{candidate} voted at {DateTime.Now:T}");
    }

    public List<string> GetNewLogs(int lastLogCount)
    {
        return _voteLog.Skip(lastLogCount).ToList();
    }

    public void ResetPoll()
    {
        foreach (var key in _votes.Keys.ToList())
        {
            _votes[key] = 0;
        }
        _totalVotes = 0;
        _voteLog.Clear();
    }
}