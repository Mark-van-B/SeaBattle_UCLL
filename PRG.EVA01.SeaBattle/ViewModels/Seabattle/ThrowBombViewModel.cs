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

    }
}
