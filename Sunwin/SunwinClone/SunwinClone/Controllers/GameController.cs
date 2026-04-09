using Microsoft.AspNetCore.Mvc;
using SunwinClone.Data;
using System.Linq;

public class GameController : Controller
{
    private readonly AppDbContext _context;

    public GameController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public JsonResult Play(int gameId, decimal bet)
    {
        var username = HttpContext.Session.GetString("user");

        if (username == null)
            return Json(new { success = false });

        var user = _context.Users.First(x => x.Username == username);
        var config = _context.GameConfig.First(x => x.GameId == gameId);
        var jackpot = _context.Jackpot.First(x => x.GameId == gameId);

        if (user.Balance < bet)
            return Json(new { success = false, msg = "Hết tiền" });

        Random rd = new Random();
        bool win = rd.NextDouble() < config.WinRate;

        decimal winAmount = win ? bet * 2 : 0;

        user.Balance += win ? winAmount - bet : -bet;

        jackpot.Amount += bet * 0.1m;

        _context.GameHistory.Add(new SunwinClone.Models.GameHistory
        {
            UserId = user.Id,
            GameId = gameId,
            BetAmount = bet,
            Result = win ? "Win" : "Lose",
            WinAmount = winAmount
        });

        _context.SaveChanges();

        return Json(new
        {
            success = true,
            win,
            balance = user.Balance,
            jackpot = jackpot.Amount
        });
    }
}