// Controllers/PollController.cs
using LivePollStreamMvc.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace LivePollStreamMvc.Controllers;

public class PollController : Controller
{
    private readonly PollStreamingService _pollService;

    public PollController(PollStreamingService pollService)
    {
        _pollService = pollService;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Cast(string candidate)
    {
        try
        {
            _pollService.CastVote(candidate);
            return Ok(new { success = true });
        }
        catch
        {
            return BadRequest(new { error = "Invalid candidate" });
        }
    }

    public async Task GetStream(CancellationToken cancellationToken)
    {
        Response.Headers.Add("Content-Type", "text/event-stream");
        Response.Headers.Add("Cache-Control", "no-cache");
        Response.Headers.Add("Connection", "keep-alive");

        var lastLogCount = 0;
        var lastTotals = _pollService.GetCurrentTotals();

        while (!cancellationToken.IsCancellationRequested)
        {
            var currentTotals = _pollService.GetCurrentTotals();
            var totalVotes = _pollService.GetTotalVotes();
            var totalsChanged = !currentTotals.SequenceEqual(lastTotals);

            var newLogs = _pollService.GetNewLogs(lastLogCount);

            if (totalsChanged || newLogs.Any())
            {
                var data = new
                {
                    totals = currentTotals,
                    totalVotes = totalVotes,
                    winner = _pollService.GetCurrentWinner(),
                    newVotes = newLogs.Any() ? newLogs : null,
                    timestamp = DateTime.Now
                };

                await Response.WriteAsync($"data: {JsonSerializer.Serialize(data)}\n\n");
                await Response.Body.FlushAsync();

                lastTotals = currentTotals;
                lastLogCount += newLogs.Count;
            }

            await Task.Delay(300, cancellationToken);
        }
    }

    [HttpPost]
    public IActionResult Reset()
    {
        _pollService.ResetPoll();
        return Ok(new { success = true });
    }
}