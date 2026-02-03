using Barber.Communication.Requests;
using Barber.Exception;
using FluentValidation;

namespace Barber.Application.UseCases.Billings.Validators
{
    public class UpdateValidator : AbstractValidator<RequestBillingUpdateJson>
    {
        public UpdateValidator()
        {            
            RuleFor(billing => billing.Date).GreaterThanOrEqualTo(DateTime.UtcNow).When(update => update.Date.HasValue).WithMessage(ResourceErrorMessages.DATE_EARLIER_THAN_NOW);
            RuleFor(billing => billing.ClientName).NotEmpty().When(update => !string.IsNullOrWhiteSpace(update.ClientName)).WithMessage(ResourceErrorMessages.MANDATORY_CLIENT);
            RuleFor(billing => billing.BarberName).NotEmpty().When(update => !string.IsNullOrWhiteSpace(update.BarberName)).WithMessage(ResourceErrorMessages.MANDATORY_BARBER);
            RuleFor(billing => billing.ServiceName).NotEmpty().When(update => !string.IsNullOrWhiteSpace(update.ServiceName)).WithMessage(ResourceErrorMessages.MANDATORY_SERVICE);
            RuleFor(billing => billing.Amount).GreaterThan(0).When(update => update.Amount.HasValue).WithMessage(ResourceErrorMessages.AMOUTH_GREATER_THAN_ZERO);
            RuleFor(billing => billing.PaymentMethod).IsInEnum().When(update => update.PaymentMethod.HasValue).WithMessage(ResourceErrorMessages.INVALID_PAYMENT);
        }
    }
}
