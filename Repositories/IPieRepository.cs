using pluralsight_empty_temp.Models;

namespace pluralsight_empty_temp.Repositories;
public interface IPieRepository
{
    IEnumerable<Pie> AllPies { get; }
    Pie GetPieById(int PieId);


}

