namespace PRG.EVA01.SeaBattle.Models
{
    public class GameLog
    {
        public int Id { get; set; }
        public int GameId { get; set; }
        public virtual Game Game { get; set; }
        public string PlayerName { get; set; }
        public string LocationLetter { get; set; }
        public string LocationNumber { get; set; }
        public string Result { get; set; }
        public DateTime CreatedOn { get; set; }

        public GameLog(int gameId, string playerName, string locationLetter, string locationNumber, string result)
        {
            this.GameId = gameId;
            this.PlayerName = playerName;
            this.LocationLetter = locationLetter;
            this.LocationNumber = locationNumber;
            this.Result = result;
            this.CreatedOn = DateTime.Now;
        }
    }
    
}