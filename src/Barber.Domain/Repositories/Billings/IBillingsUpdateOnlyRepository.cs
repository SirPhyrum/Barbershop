using Barber.Domain.Entities;

namespace Barber.Domain.Repositories.Billings
{
    public interface IBillingsUpdateOnlyRepository
    {
        Task<Billing?> GetById(Guid id);
        void Update(Billing billing);
    }
}
