using PRG.EVA01.SeaBattle.Models;

namespace PRG.EVA01.SeaBattle.ViewModels.Seabattle
{
    public class EndGameViewModel
    {
        public string PlayerName { get; set; }
        public int AmountOfBoats { get; set; }
        public int AmountOfSunkBoats { get; set; }
        public double Score { get; set; }
        public List<Boat> Boats { get; set; }

        public string EndResult { get; set; }
    }
}
