using Barber.Communication.Requests;
using Barber.Exception;
using FluentValidation;

namespace Barber.Application.UseCases.Billings.Validators
{
    public class BillingValidator : AbstractValidator<RequestBillingJson>
    {
        public BillingValidator()
        {
            RuleFor(billing => billing.Date).GreaterThanOrEqualTo(DateTime.UtcNow).WithMessage(ResourceErrorMessages.DATE_EARLIER_THAN_NOW);
            RuleFor(billing => billing.ClientName).NotEmpty().WithMessage(ResourceErrorMessages.MANDATORY_CLIENT);
            RuleFor(billing => billing.BarberName).NotEmpty().WithMessage(ResourceErrorMessages.MANDATORY_BARBER);
            RuleFor(billing => billing.ServiceName).NotEmpty().WithMessage(ResourceErrorMessages.MANDATORY_SERVICE);
            RuleFor(billing => billing.Amount).GreaterThan(0).WithMessage(ResourceErrorMessages.AMOUTH_GREATER_THAN_ZERO);
            RuleFor(billing => billing.PaymentMethod).IsInEnum().WithMessage(ResourceErrorMessages.INVALID_PAYMENT);
        }
    }
}
