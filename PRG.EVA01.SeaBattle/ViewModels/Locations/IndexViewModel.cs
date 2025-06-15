using System.ComponentModel.DataAnnotations;

namespace PRG.EVA01.SeaBattle.ViewModels.Locations
{
    public class IndexViewModel
    {
        [Display(Name = "ID")]
        public int Id {  get; set; }
        public string Letter { get; set; }
        public string Number { get; set; }
    }
}
