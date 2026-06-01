using pluralsight_empty_temp.Models;

namespace pluralsight_empty_temp.ViewModelsFolder
{
    public class PieListViewModel
    {
        public IEnumerable<Pie>? Pies { get; set; }
        public string? CurrentCategory { get; set; }
    }
}
