using System.Xml.Linq;

namespace PRG.EVA01.SeaBattle.Models
{
    public class Game
    {
        public int Id { get; set; }
        public List<Boat> Boats { get; set; }
        public string PlayerName { get; set; }
        public DateTime StartedPlayingOn { get; set; }
        public int AttemptsRemaining { get; set; }

        private int _boardSize;
        public int BoardSize
        {
            get { return _boardSize; }
            set 
            {
                if (value >= 2) _boardSize = value;
                else _boardSize = 6;
            }
        }


        private int _amountOfBoats;
        public int AmountOfBoats
        {
            get { return _amountOfBoats; }
            set 
            {
                if (value > BoardSize * BoardSize) _amountOfBoats = BoardSize * BoardSize;
                else if (value < 1) _amountOfBoats = 1;
                else _amountOfBoats = value; 
            }
        }

        private int _maximumAttempts;
        public int MaximumAttempts
        {
            get { return _maximumAttempts; }
            set 
            {
                if (value < AmountOfBoats) _maximumAttempts = AmountOfBoats;
                else _maximumAttempts = value; 
            }
        }

        public Game()
        {
            //this.Id = new Random().Next(0, 100) * new Random().Next(0, 100);
            //this.Boats = new();
            //this.PlayerName = "Player 1";
            //this.StartedPlayingOn = DateTime.Now;
            //this.AmountOfBoats = 3;
            //this.BoardSize = 6;
            //this.MaximumAttempts = 10;
            //this.AttemptsRemaining = MaximumAttempts;
        }

        public Game(string playerName, int boardSize, int amountOfStartingBoats, int maximumAttempts)
        {
            this.Id = new Random().Next(0, 100) * new Random().Next(0, 100);
            this.Boats = new();
            this.StartedPlayingOn = DateTime.Now;
            this.PlayerName = playerName;
            this.BoardSize = boardSize;
            this.AmountOfBoats = amountOfStartingBoats;
            this.MaximumAttempts = maximumAttempts;
            this.AttemptsRemaining = maximumAttempts;
        }

        /// <summary>
        /// Takes the location, checks list for availability before adding the boat on that spot.
        /// </summary>
        /// <param name="location"></param>
        /// <returns>Succesful? True/False</returns>
        public async Task<bool> AddBoatAsync(Location location)
        {
            Boat boat = new Boat() { Location = location, Status = BoatStatus.Active };
            if (!CheckLocationForBoats(boat.Location))
            {
                Boats.Add(boat);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Checks the given Location for any Boats.
        /// </summary>
        /// <param name="letter"></param>
        /// <param name="number"></param>
        /// <returns>Is there a Boat in this Location? y/n</returns>
        public bool CheckLocationForBoats(Location thisLocation)
        {
            foreach (Boat b in Boats)
            {
                if (b.Location.Equals(thisLocation))
                    return true;
            }
            return false;
        }

        /// <summary>
        /// Goes through the list to count how many boats have sunk so far.
        /// </summary>
        /// <returns>The amount of sunk boats.</returns>
        public int CountSunkBoats()
        {
            int amount = 0;
            foreach(Boat b in Boats)
            {
                if (b.Status == BoatStatus.Sunk) amount++;
            }
            return amount;
        }

        /// <summary>
        /// Looks for Boats whose Location matches the given Location.
        /// </summary>
        /// <param name="thisLocation">the location to compare to.</param>
        /// <returns>The Boat with corresponding Location, if there's one.</returns>
        public Boat GetBoatByLocation(Location thisLocation)
        {
            foreach (Boat b in Boats)
            {
                if (b.Location.Equals(thisLocation))
                    return b;
            }
            return null;
        }

        /// <summary>
        /// Checks if the user inputs count as valid coordinates.
        /// </summary>
        /// <param name="letter"></param>
        /// <param name="number"></param>
        /// <returns>Valid input? y/n</returns>
        public bool InputChecker(string letter, string number)
        {
            int intNumber;
            try {intNumber = int.Parse(number);}
            catch  {return false;}
            
            char charLetter = ' ';
            if (letter != null && letter.Length == 1) charLetter = Convert.ToChar(letter);

            bool validInput = false;
            if ((charLetter >= 65 && charLetter < BoardSize+65) && (intNumber > 0 && intNumber <= BoardSize))
            {
                validInput = true;
            }
            return validInput;
        }

        /// <summary>
        /// Sets the status of the given boat to "Sunk".
        /// </summary>
        /// <param name="boat">The boat that has been sunk.</param>
        /// <returns>The amount of sunk boats so far.</returns>
        public void SinkBoat(Boat boat)
        {
            foreach (Boat b in Boats)
            {
                if (b.Location.Equals(boat.Location)) b.Status = BoatStatus.Sunk;
            }
        }
    }
}
