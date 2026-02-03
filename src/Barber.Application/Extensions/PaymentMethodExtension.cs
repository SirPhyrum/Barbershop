using Barber.Application.UseCases.Billings.Reports;
using Barber.Domain.Enums;
using System.Reflection;

namespace Barber.Application.Extensions
{
    public static class PaymentMethodExtension
    {
        public static string PaymentMethodString(this PaymentMethod paymentMethod)
        {
            return paymentMethod switch
            {
                PaymentMethod.Card => ResourceReportMessages.PAYMENT_METHOD_CARD,
                PaymentMethod.Cash => ResourceReportMessages.PAYMENT_METHOD_CASH,
                PaymentMethod.Pix => ResourceReportMessages.PAYMENT_METHOD_PIX,
                PaymentMethod.Other => ResourceReportMessages.PAYMENT_METHOD_OTHER,
                _ => string.Empty
            };
        }
    }
}
