using Barber.Domain.Entities;
using Barber.Domain.Filters;
using Barber.Exception;
using FluentValidation;

namespace Barber.Application.UseCases.Billings.Validators
{
    public class FiltersValidator : AbstractValidator<FiltersGetAll>
    {
        public FiltersValidator()
        {
            RuleFor(filters => filters.Status).IsInEnum().WithMessage(ResourceErrorMessages.INVALID_STATUS);
            RuleFor(filters => filters.Order).IsInEnum().WithMessage(ResourceErrorMessages.INVALID_ORDERING);
            RuleFor(filters => filters.Page).GreaterThanOrEqualTo(0).When(filters => filters.Page.HasValue).WithMessage(ResourceErrorMessages.PAGE_NUMBER_LESS_THAN_ZERO);
            RuleFor(filters => filters.BillingsForPage).GreaterThan(0).When(filters => filters.BillingsForPage.HasValue).WithMessage(ResourceErrorMessages.ITEMS_FOR_PAGE_LESS_THAN_ZERO);
        }
    }
}
