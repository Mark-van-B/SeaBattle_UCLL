namespace PRG.EVA01.SeaBattle.Models
{
    public class Location
    {
        public int Id { get; set; }
        public string Letter { get; set; }
        public string Number { get; set; }


        // Without this override, the boats in the actual game don't get addressed.
        public override bool Equals(Object o)
        {
            if (o is Location location)
            {
                return (this.Letter == location.Letter && this.Number == location.Number);
            }
            return false;
        }

    }
}
