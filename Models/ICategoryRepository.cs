namespace pluralsight_empty_temp.Models
{
    public interface ICategoryRepository
    {
        Task<List<Category>> GetAll();
    }
}
