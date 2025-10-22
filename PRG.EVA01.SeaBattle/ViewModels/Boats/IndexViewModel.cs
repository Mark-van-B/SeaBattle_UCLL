using PRG.EVA01.SeaBattle.Models;
using System.ComponentModel.DataAnnotations;

namespace PRG.EVA01.SeaBattle.ViewModels.Boats
{
    public class IndexViewModel
    {
        [Display(Name = "ID")]
        public int Id { get; set; }
        [Display(Name = "Game ID")]
        public int GameId { get; set; }
        [Display(Name = "Location ID")]
        public int LocationId { get; set; }
        public virtual Location Location { get; set; }

        public string Letter { get { return Location.Letter; }}

        public string Number { get { return Location.Number; } }
        public BoatStatus Status { get; set; }
    }
}
