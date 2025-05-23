namespace PRG.EVA01.SeaBattle.Models
{
    public class ListOfGames
    {
        public int CurrentGameId { get; set; }
        public List<Game> GamesList { get; private set; }

        public ListOfGames() 
        {

            this.GamesList = FetchGamesList();
        }

        private List<Game> FetchGamesList()
        {
            return new List<Game>();
        }

        public void Update(Game game)
        {

            this.GamesList.Add(game);
            this.CurrentGameId = game.Id;

            // GamesList store in DB;
        }

    }
}
