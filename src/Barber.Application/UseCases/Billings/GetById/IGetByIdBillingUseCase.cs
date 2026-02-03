using Barber.Communication.Responses;

namespace Barber.Application.UseCases.Billings.GetById
{
    public interface IGetByIdBillingUseCase
    {
        Task<ResponseBillingJson> Excecute(Guid id);
    }
}
