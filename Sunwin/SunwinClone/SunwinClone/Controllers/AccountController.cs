using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[HttpPost]
public IActionResult Login(string username, string password)
{
    var user = _context.Users
        .FirstOrDefault(x => x.Username == username && x.Password == password);

    if (user == null)
        return Json(new { success = false });

    HttpContext.Session.SetString("user", user.Username);

    return Json(new
    {
        success = true,
        balance = user.Balance
    });
}