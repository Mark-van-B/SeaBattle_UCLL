using PRG.EVA01.SeaBattle.Models;
using System.ComponentModel.DataAnnotations;

namespace PRG.EVA01.SeaBattle.ViewModels.GameLogs
{
    public class IndexViewModel
    {
        [Display(Name = "ID")]
        public int Id { get; set; }
        [Display(Name = "Game ID")]
        public int GameId { get; set; }
        public Game Game { get; set; }

        [Display(Name = "Player name")]
        public string PlayerName { get; set; }
        [Display(Name = "Location letter")]
        public string LocationLetter { get; set; }
        [Display(Name = "Location number")]
        public string LocationNumber { get; set; }
        public string Result { get; set; }
        [Display(Name = "Created on")]
        public DateTime CreatedOn { get; set; }
    }
}
