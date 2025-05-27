using Humanizer.DateTimeHumanizeStrategy;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.CodeAnalysis.FlowAnalysis.DataFlow;

namespace PRG.EVA01.SeaBattle.Models
{
    public enum BoatStatus
    {
        Active,
        Sunk
    }
    public class Boat : IComparable
    {
        public int Id { get; set; }

        public int GameId { get; set; }

        public virtual Game game{ get; set; }
        public int LocationId { get; set; }
        public virtual Location Location { get; set; }
        public BoatStatus Status { get; set; }

        /// <summary>
        /// Sorts Boats by Letter and then Number of their Locations.
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public int CompareTo(object? obj)
        {
            if (obj == null) return 1;

            Boat thatBoat = obj as Boat;
            if (thatBoat != null)
            {
                // Compare Letters. If they're the same, then compare Numbers instead.

                int result = ((char)this.Location.Letter[0]).CompareTo((char)thatBoat.Location.Letter[0]);

                if (result == 0) return int.Parse(this.Location.Number).CompareTo(int.Parse(thatBoat.Location.Number));

                else return result;
            }
            else throw new ArgumentException("Object is not a Boat");
        }
    } 
}
