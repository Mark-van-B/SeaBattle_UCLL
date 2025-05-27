namespace PRG.EVA01.SeaBattle.Models
{
    public class ListOfGames
    {
        public int CurrentGameId { get; set; }
        public List<Game> GamesList { get; private set; }

        public ListOfGames() 
        {

            this.GamesList = new(); 
        }

        public void SetGamesList(List<Game> dbList)
        {
            this.GamesList = dbList;
        }
        public void AddToList(Game game)
        {

            this.GamesList.Add(game);
            this.CurrentGameId = game.Id;

            // GamesList store in DB;
        }

    }
}
