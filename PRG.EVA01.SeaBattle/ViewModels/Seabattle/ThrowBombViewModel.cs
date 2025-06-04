using PRG.EVA01.SeaBattle.Models;

namespace PRG.EVA01.SeaBattle.ViewModels.Seabattle
{
    public class ThrowBombViewModel
    {
        public Game Game { get; set; }
        public string BombingResult { get; set; }
        public Location Location { get; set; }
        public int AmountOfSunkBoats { get; set; }
        public string BoardSize { get; set; }
        public string GameBoardSizeCSS { get; set; }

        public int BoatsRemaining => Game.AmountOfBoats - AmountOfSunkBoats;

        public string GameBoardAlignment =>  Game.BoardSize > 6 ? "flex-start" : "center";
        public string StartTime => Game.StartedPlayingOn.ToString("HH:mm:ss");
        public string StartDate => Game.StartedPlayingOn.ToString("  (ddd dd/MM/yyyy)");


        public string GetButtonColour(char letter, int number)
        {
            string letterToString = letter.ToString();
            string numberToString = number.ToString();

            bool clicked = Game.ClickLogger.Any(loc => loc.Letter == letterToString && loc.Number == numberToString);
            bool hit = Game.Boats.Any(boat => boat.Location.Letter == letterToString && boat.Location.Number == numberToString);

            if (clicked && hit)
                return "background-color: rgba(240, 128, 128,1);";
            if (clicked && !hit)
                return "background-color: lightgreen;";
            return "";
        }


    }
}
