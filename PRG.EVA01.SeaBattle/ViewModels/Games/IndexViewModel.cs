using PRG.EVA01.SeaBattle.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PRG.EVA01.SeaBattle.ViewModels.Games
{
    public class IndexViewModel
    {
        [Display(Name = "ID")]
        public int Id { get; set; }
        public virtual ICollection<Boat> Boats { get; set; }
        [Display(Name ="Player name")]
        public string PlayerName { get; set; }
        [Display(Name = "Started playing on")]
        public DateTime StartedPlayingOn { get; set; }
        [Display(Name = "Ongoing")]
        public bool IsOngoing { get; set; }
        [Display(Name = "Game Status")]
        public string EndResult { get; set; }
        public List<Location> ClickLogger { get; set; }
        [Display(Name = "Board size")]
        public int BoardSize { get; set; }
        [Display(Name = "Fleet size")]
        public int AmountOfBoats { get; set; }
        [Display(Name = "Attempts remaining")]
        public int AttemptsRemaining { get; set; }
        [Display(Name = "Max. attempts")]
        public int MaximumAttempts { get; set; }
    }
}
