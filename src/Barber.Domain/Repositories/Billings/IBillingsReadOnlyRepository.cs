using Barber.Domain.Entities;
using Barber.Domain.Filters;

namespace Barber.Domain.Repositories.Billings
{
    public interface IBillingsReadOnlyRepository
    {
        Task<List<Billing>> GetAll(FiltersGetAll filters);
        Task<Billing?> GetById(Guid id);
        Task<List<Billing>> FilterByWeek(int week, int year);
    }
}
