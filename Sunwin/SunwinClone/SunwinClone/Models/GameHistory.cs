public class GameHistory
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int GameId { get; set; }
    public decimal BetAmount { get; set; }
    public string Result { get; set; }
    public decimal WinAmount { get; set; }
}