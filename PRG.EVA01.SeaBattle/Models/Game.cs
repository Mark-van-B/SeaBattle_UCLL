using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using System.Drawing;
using System.Xml.Linq;

namespace PRG.EVA01.SeaBattle.Models
{
    public class Game
    {
        public int Id { get; set; }
        public virtual ICollection<Boat> Boats { get; set; }
        public string PlayerName { get; set; }
        public DateTime StartedPlayingOn { get; set; }
        public int AttemptsRemaining { get; set; }
        public bool IsOngoing { get; set; }
        public List<Location> ClickLogger { get; set; }

        private int _boardSize;
        public int BoardSize
        {
            get { return _boardSize; }
            set 
            {
                if (value < 2) _boardSize = 6;
                else if (value > 69) _boardSize = 69;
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

        public Game(){}

        public Game(string playerName, int boardSize, int amountOfStartingBoats, int maximumAttempts)
        {
            this.Boats = new List<Boat>();
            this.StartedPlayingOn = DateTime.Now;
            this.PlayerName = playerName;
            this.BoardSize = boardSize;
            this.AmountOfBoats = amountOfStartingBoats;
            this.MaximumAttempts = maximumAttempts;
            this.AttemptsRemaining = maximumAttempts;
            this.IsOngoing = true;
            this.ClickLogger = new();
        }

        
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
        public bool IsValidInput(string letter, string number)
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
        /// Pulls random coordinates from an API and assigns boats to them.
        /// </summary>
        /// <returns>The promise that there'll be boats assigned to the locations</returns>
        public async Task LoadBoatsAsync()
        {
            HttpClient httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri("https://mgp32-api.azurewebsites.net");
            List<Task<HttpResponseMessage>> responses = new();

            // Fills the list with request-senders.
            for (int i = 0; i < AmountOfBoats; i++)
            {
                responses.Add(httpClient.GetAsync($"randomlocation/get/{BoardSize}"));
            }

            // once the list is filled, make the GET-requests all at once before continuing.
            foreach (Task<HttpResponseMessage> response in responses)
            {
                HttpResponseMessage responseMessage = await response;
                Location location = await responseMessage.Content.ReadFromJsonAsync<Location>();

                // This weeds out any duplicates by getting a new value for it.
                if (HasAddedBoat(location) == false)
                {
                    do
                    {
                        Task<HttpResponseMessage> newResponse = httpClient.GetAsync($"randomlocation/get/{BoardSize}");
                        HttpResponseMessage newResponseMessage = await newResponse;
                        location = await newResponseMessage.Content.ReadFromJsonAsync<Location>();

                    } while (HasAddedBoat(location) == false);
                }
            }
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
        /// Checks if the input location has not been attempted before, and updates the game state if true.
        /// </summary>
        /// <param name="thisLocation">The attempted location.</param>
        public bool IsValidAttempt(Location thisLocation)
        {
            foreach (Location location in this.ClickLogger){
                if (thisLocation.Equals(location)) return false;
            }
            
            UpdateAttempts(thisLocation);
            return true;  
        }

        /// <summary>
        /// Updates remaining attempts and adds the location to the list of attempts.
        /// </summary>
        private void UpdateAttempts(Location thislocation)
        {
            AttemptsRemaining--;
            this.ClickLogger.Add(thislocation);


        }
    }
}
