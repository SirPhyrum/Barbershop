using Barber.Communication.Requests;
using Barber.Communication.Responses;

namespace Barber.Application.UseCases.Billings.GetAll
{
    public interface IGetAllBillingUseCase
    {
        Task<ResponseBillingsJson> Execute(RequestFiltersGetAllJson request);
    }
}
