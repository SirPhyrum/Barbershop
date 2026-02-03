using Barber.Application.UseCases.Billings.Reports;
using Barber.Domain.Enums;

namespace Barber.Application.Extensions
{
    public static class StatusExtension
    {
        public static string StatusString(this Status status)
        {
            return status switch
            {
                Status.Paid => ResourceReportMessages.STATUS_PAID,
                Status.Canceled => ResourceReportMessages.STATUS_CANCELED,
                _ => string.Empty
            };
        }
    }
}
