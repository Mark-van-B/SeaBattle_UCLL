using PRG.EVA01.SeaBattle.Models;
using System.ComponentModel.DataAnnotations;

namespace PRG.EVA01.SeaBattle.ViewModels.GameLogs
{
    public class IndexViewModel
    {
        public int Id { get; set; }
        public int GameId { get; set; }
        public virtual Game Game { get; set; }

        [Display(Name = "Player Name")]
        public string PlayerName { get; set; }
        [Display(Name = "Location Letter")]
        public string LocationLetter { get; set; }
        [Display(Name = "Location NUmber")]
        public string LocationNumber { get; set; }
        public string Result { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
