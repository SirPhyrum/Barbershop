using AutoMapper;
using Barber.Application.UseCases.Billings.Validators;
using Barber.Communication.Requests;
using Barber.Domain.Repositories;
using Barber.Domain.Repositories.Billings;
using Barber.Exception;
using Barber.Exception.ExceptionsBase;

namespace Barber.Application.UseCases.Billings.Update
{
    public class UpdateBillingUseCase : IUpdateBillingUseCase
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IBillingsUpdateOnlyRepository _repository;

        public UpdateBillingUseCase(IMapper mapper, IUnitOfWork unitOfWork, IBillingsUpdateOnlyRepository repository)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _repository = repository;            
        }

        public async Task Execute(Guid id, RequestBillingUpdateJson request)
        {
            Validate(request);

            var billing = await _repository.GetById(id);

            if (billing is null)
            {
                throw new NotFoundException(ResourceErrorMessages.ORDER_NOT_FOUND);
            }

            _mapper.Map(request, billing);

            billing.UpdatedAt = DateTime.UtcNow;

            _repository.Update(billing);

            await _unitOfWork.Commit();
        }

        private void Validate(RequestBillingUpdateJson request)
        {
            var result = new UpdateValidator().Validate(request);//valida a request, função interna do fluent validator

            if (!result.IsValid)
            {
                var errorMessages = result.Errors.Select(f => f.ErrorMessage).ToList();//faz a lista de erros usando o FluentValidation

                throw new ErrorOnValidationException(errorMessages);
            }
        }
    }
}
