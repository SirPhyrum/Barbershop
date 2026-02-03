using AutoMapper;
using Barber.Application.UseCases.Billings.Validators;
using Barber.Communication.Requests;
using Barber.Communication.Responses;
using Barber.Domain.Filters;
using Barber.Domain.Repositories.Billings;
using Barber.Exception.ExceptionsBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Barber.Application.UseCases.Billings.GetAll
{
    public class GetAllBillingUseCase : IGetAllBillingUseCase
    {
        private readonly IMapper _mapper;
        private readonly IBillingsReadOnlyRepository _repository;

        public GetAllBillingUseCase(IMapper mapper, IBillingsReadOnlyRepository repository)
        {
            _mapper = mapper;
            _repository = repository;
        }
        public async Task<ResponseBillingsJson> Execute(RequestFiltersGetAllJson request)
        {
            var filters = _mapper.Map<FiltersGetAll>(request);

            Validate(filters);

            var result = await _repository.GetAll(filters);

            return new ResponseBillingsJson
            {
                Billings = _mapper.Map<List<ResponseShortBillingJson>>(result)
            };
        }

        private void Validate(FiltersGetAll filters)
        {
            var validator = new FiltersValidator().Validate(filters);

            if (!validator.IsValid)
            {
                var errorMessages = validator.Errors.Select(error => error.ErrorMessage).ToList();

                throw new ErrorOnValidationException(errorMessages);
            }
        }

    }
}
