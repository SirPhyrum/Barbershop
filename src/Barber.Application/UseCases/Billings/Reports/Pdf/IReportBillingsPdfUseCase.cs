using Barber.Communication.Responses;

namespace Barber.Application.UseCases.Billings.Reports.Excel
{
    public interface IReportBillingsPdfUseCase
    {
        public Task<byte[]> Excecute(int week, int year);
    }
}
