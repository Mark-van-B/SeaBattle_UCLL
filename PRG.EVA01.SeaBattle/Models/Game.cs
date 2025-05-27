using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using System.Drawing;
using System.Xml.Linq;

namespace PRG.EVA01.SeaBattle.Models
{
    public class Game
    {
        private static int _nextId = ReadNextId();

        #region Properties
        public int Id { get; set; }
        public List<Boat> Boats { get; set; }
        public string PlayerName { get; set; }
        public DateTime StartedPlayingOn { get; set; }
        public int AttemptsRemaining { get; set; }
        public bool IsOngoing { get; set; }
        [NotMapped] // This excludes Clicklogger from the database.
        public bool[,,] ClickLogger { get; set; }

        private int _boardSize;
        public int BoardSize
        {
            get { return _boardSize; }
            set 
            {
                if (value < 2) _boardSize = 6;
                else _boardSize = value;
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
        #endregion

        #region Constructors
        public Game(){}

        public Game(string playerName, int boardSize, int amountOfStartingBoats, int maximumAttempts)
        {
            this.Id = ReadNextId();
            UpdateNextId();
            this.Boats = new();
            this.StartedPlayingOn = DateTime.Now;
            this.PlayerName = playerName;
            this.BoardSize = boardSize;
            this.AmountOfBoats = amountOfStartingBoats;
            this.MaximumAttempts = maximumAttempts;
            this.AttemptsRemaining = maximumAttempts;
            this.IsOngoing = true;
            this.ClickLogger = new bool[boardSize, boardSize, 2];
        }
        #endregion

        #region Methods
        /// <summary>
        /// Takes the location, checks list for availability before adding the boat on that spot.
        /// </summary>
        /// <param name="location"></param>
        /// <returns>Succesful? True/False</returns>
        public bool HasAddedBoat(Location location)
        {
            Boat boat = new Boat() { Location = location, Status = BoatStatus.Active };
            if (!IsThereABoat(boat.Location))
            {
                Boats.Add(boat);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Checks the given Location for any Boats.
        /// </summary>
        /// <returns>Is there a Boat in this Location? y/n</returns>
        public bool IsThereABoat(Location thisLocation)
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

        /// <summary>
        /// Update the game state through a placeholder array of booleans.
        /// </summary>
        /// <param name="thisLocation">The location tied to to the pressed button.</param>
        /// <param name="hitOrMiss"></param>
        /// <returns>
        /// FALSE if the location has been attempted before.
        /// </returns>
        public bool IsNewAttempt(Location thisLocation, bool hitOrMiss)
        {
            char letterToChar = Convert.ToChar(thisLocation.Letter);
            int letterToInt = letterToChar - 65;
            int numberToInt = int.Parse(thisLocation.Number) - 1; // No safety installed because this happens after InputChecker().

            bool hasNotBeenClicked = UpdateRemainingAttempts(letterToInt, numberToInt); //needs to happen BEFORE the logger gets updated, hence variable instead of just returning the function's output.

            UpdateClickLogger(letterToInt, numberToInt, hitOrMiss); 
            return hasNotBeenClicked;
        }

        /// <summary>
        /// Update the ClickLogger placeholder.
        /// </summary>
        /// <param name="letter"></param>
        /// <param name="number"></param>
        /// <param name="hitOrMiss"></param>
        private void UpdateClickLogger(int letter, int number, bool hitOrMiss)
        {
            ClickLogger[letter, number, 0] = true; // "true" because the button got clicked.
            ClickLogger[letter, number, 1] = hitOrMiss; // variable because it may or may not be a hit.
        }
        /// <summary>
        /// If the given input hasn't been attempted before, then adjust the remaining attempts.
        /// </summary>
        /// <param name="letter"></param>
        /// <param name="number"></param>
        /// <returns>TRUE if the remaining attempts got updated. </returns>
        private bool UpdateRemainingAttempts(int letter, int number)
        {
            if (!ClickLogger[letter, number, 0])
            {
                AttemptsRemaining--;
                return true;
            }
            else return false;
        }
        private static int ReadNextId()
        {
            string path = "NextId.txt";
            if (!File.Exists(path)) File.WriteAllText(path, "1");

            if (int.TryParse(File.ReadAllText(path), out int nextId)) return nextId;
            else return 1;
        }

        private static void UpdateNextId()
        {
            _nextId++;
            string lastIdString = _nextId.ToString();
            File.WriteAllText("NextId.txt",lastIdString);
        }
        #endregion
    }
}
