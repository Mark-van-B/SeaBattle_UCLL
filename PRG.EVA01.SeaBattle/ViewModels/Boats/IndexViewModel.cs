using PRG.EVA01.SeaBattle.Models;

namespace PRG.EVA01.SeaBattle.ViewModels.Boats
{
    public class IndexViewModel
    {
        public int Id { get; set; }

        public int GameId { get; set; }
        public int LocationId { get; set; }
        public virtual Location Location { get; set; }

        public string Letter { get { return Location.Letter; }}

        public string Number { get { return Location.Number; } }
        public BoatStatus Status { get; set; }
    }
}
