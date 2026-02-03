using AutoMapper;
using Barber.Communication.Responses;
using Barber.Domain.Repositories.Billings;
using Barber.Exception;
using Barber.Exception.ExceptionsBase;

namespace Barber.Application.UseCases.Billings.GetById
{
    public class GetByIdBillingUseCase : IGetByIdBillingUseCase
    {
        private readonly IMapper _mapper;
        private readonly IBillingsReadOnlyRepository _repository;

        public GetByIdBillingUseCase(IMapper mapper, IBillingsReadOnlyRepository repository)
        {
            _mapper = mapper;
            _repository = repository;
        }

        public async Task<ResponseBillingJson> Excecute(Guid id)
        {
            var billing = await _repository.GetById(id);

            if (billing is null)
            {
                throw new NotFoundException(ResourceErrorMessages.ORDER_NOT_FOUND);
            }

            return _mapper.Map<ResponseBillingJson>(billing);            
        }
    }
}
