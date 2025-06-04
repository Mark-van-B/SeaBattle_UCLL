using Microsoft.Build.Evaluation;
using PRG.EVA01.SeaBattle.Models;
using System.ComponentModel.DataAnnotations;

namespace PRG.EVA01.SeaBattle.ViewModels.Seabattle
{
    public class NewGameViewModel
    {
        public string PlayerName { get; set; }
        public int BoardSize { get; set; }
        public int AmountOfBoats { get; set; }
        public int MaximumAttempts { get; set; }
            
    }
}
