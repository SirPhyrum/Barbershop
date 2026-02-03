using Barber.Communication.Requests;
using Barber.Communication.Responses;

namespace Barber.Application.UseCases.Billings.Register
{
    public interface IRegisterBillingUseCase
    {
        Task<ResponseRegisterBillingJson> Excecute(RequestBillingJson request);
    }
}
