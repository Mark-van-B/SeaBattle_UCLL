namespace PRG.EVA01.SeaBattle.Models
{
    public class ContinueGameResult
    {
        public Game Game { get; set; }
        public Dictionary<string,string> ModelErrors { get; set; }
        public bool IsSuccess => ModelErrors.Count == 0; // If no errors, then great success!!

        public ContinueGameResult()
        {
            ModelErrors = new();    
        }
    }
}
