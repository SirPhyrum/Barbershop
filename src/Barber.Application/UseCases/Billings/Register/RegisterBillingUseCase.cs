using AutoMapper;
using Barber.Application.UseCases.Billings.Validators;
using Barber.Communication.Requests;
using Barber.Communication.Responses;
using Barber.Domain.Entities;
using Barber.Domain.Repositories;
using Barber.Domain.Repositories.Billings;
using Barber.Exception.ExceptionsBase;

namespace Barber.Application.UseCases.Billings.Register
{
    public class RegisterBillingUseCase : IRegisterBillingUseCase
    {
        private readonly IBillingsWriteOnlyRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public RegisterBillingUseCase(
            IBillingsWriteOnlyRepository repository,
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ResponseRegisterBillingJson> Excecute(RequestBillingJson request)
        {
            Validate(request);//valida se a request está ok

            var entity = _mapper.Map<Billing>(request);//converte a request em uma entidade que será passada para o banco de dados via repositório

            IncludeIdAndcomplementaryDates(entity);

            await _repository.Add(entity);//adiciona a entidade ao repositório

            await _unitOfWork.Commit();//salva as alterações no banco de dados

            return _mapper.Map<ResponseRegisterBillingJson>(entity);
        }

        private void IncludeIdAndcomplementaryDates(Billing entity)
        {
            entity.Id = Guid.NewGuid();
            entity.CreatedAt = DateTime.Now;
            entity.UpdatedAt = DateTime.Now;
            
        }

        private void Validate(RequestBillingJson request)
        {
            var result = new BillingValidator().Validate(request);//valida a request, função interna do fluent validator

            if (!result.IsValid)
            {
                var errorMessages = result.Errors.Select(f => f.ErrorMessage).ToList();//faz a lista de erros usando o FluentValidation

                throw new ErrorOnValidationException(errorMessages);
            }
        }
    }
}
