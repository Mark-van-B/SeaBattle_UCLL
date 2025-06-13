using PRG.EVA01.SeaBattle.Models;
using System;

namespace PRG.EVA01.SeaBattle.ViewModels.Seabattle
{
    public class EndGameViewModel
    {
        public string PlayerName { get; set; }
        public int AmountOfBoats { get; set; }
        public int AmountOfSunkBoats { get; set; }
        public double Score { get; set; }
        public List<Boat> Boats { get; set; }


        private int _boatsRemaining;

        public int BoatsRemaining
        {
            get { return (AmountOfBoats - AmountOfSunkBoats); }
        }
        public string Result
        {
            get
            {
                if (BoatsRemaining == 0)
                {
                    return "<span style=\"color: green;\"><b>Congratulations, you won!</b></span>";
                }
                else
                {
                    return "<span style=\"color: red;\"><b>Sorry, better luck next time!</b></span>";
                }
            }
        }


    }
}
