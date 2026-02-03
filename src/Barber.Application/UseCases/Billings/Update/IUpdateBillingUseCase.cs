using Barber.Communication.Requests;

namespace Barber.Application.UseCases.Billings.Update
{
    public interface IUpdateBillingUseCase
    {
        Task Execute(Guid id, RequestBillingUpdateJson request);
    }
}
