using Barber.Communication.Responses;

namespace Barber.Application.UseCases.Billings.Reports.Excel
{
    public interface IReportBillingsExcelUseCase
    {
        public Task<byte[]> Excecute(int week, int year);
    }
}
