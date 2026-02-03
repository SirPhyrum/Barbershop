using Barber.Domain.Entities;

namespace Barber.Domain.Repositories.Billings
{
    public interface IBillingsWriteOnlyRepository
    {
        Task Add(Billing billing);        
        Task<bool> Delete(Guid id);        
    }
}
