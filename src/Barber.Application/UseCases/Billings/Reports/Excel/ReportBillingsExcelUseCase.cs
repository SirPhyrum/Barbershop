using AutoMapper;
using Barber.Application.Extensions;
using Barber.Communication.Responses;
using Barber.Domain.Repositories.Billings;
using ClosedXML.Excel;
using System.Collections.Generic;
using System.Globalization;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Barber.Application.UseCases.Billings.Reports.Excel
{
    public class ReportBillingsExcelUseCase : IReportBillingsExcelUseCase
    {
        private readonly IBillingsReadOnlyRepository _repository;
        
        private const string CURRENCY_SYMBOL = "R$";

        public ReportBillingsExcelUseCase(IBillingsReadOnlyRepository repository)
        {
            _repository = repository;
        }
        public async Task<byte[]> Excecute(int week, int year)
        {
            var billings = await _repository.FilterByWeek(week, year);//pega o que vai ser passado pro excel

            if (billings.Count == 0)
                return [];

            using var workbook = new XLWorkbook();//o XLWorkbook, assim como outros manipuladores de arquivos, não liberam a memória que está sendo usada sozinhos, o using garante que o espaço de memória utilizado vai ser encerrado junto do escopo

            workbook.Author = "Thiago Fernandes";
            workbook.Style.Font.FontSize = 12;
            workbook.Style.Font.FontName = "Calibri";

            var sheetName = $"{ResourceReportMessages.WEEK} {week} - {year}";

            var worksheet = workbook.Worksheets.Add(sheetName);

            InsertHeader(worksheet);

            var raw = 2;

            foreach (var billing in billings)//inclui linha a linha a linha no excel
            {
                worksheet.Cell($"A{raw}").Value = billing.Date;
                worksheet.Cell($"B{raw}").Value = billing.BarberName;
                worksheet.Cell($"C{raw}").Value = billing.ClientName;
                worksheet.Cell($"D{raw}").Value = billing.ServiceName;
                worksheet.Cell($"E{raw}").Value = billing.Amount;
                worksheet.Cell($"F{raw}").Value = billing.PaymentMethod.PaymentMethodString();
                worksheet.Cell($"G{raw}").Value = billing.Status.StatusString();

                worksheet.Cell($"E{raw}").Style.NumberFormat.Format = $"{CURRENCY_SYMBOL} #,##0.00";
                worksheet.Cell($"E{raw}").Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);

                raw++;
            }

                var file = new MemoryStream();//cria o espaço de memória onde vai ser guardado o arquivo

                workbook.SaveAs(file);//salva o arquivo no espaço de memória

                return file.ToArray();//retorna o arquivo como um array de bytes
            
        }

        private void InsertHeader(IXLWorksheet worksheet)
        {
            worksheet.Cell("A1").Value = ResourceReportMessages.DATE;
            worksheet.Cell("B1").Value = ResourceReportMessages.BARBER_NAME;
            worksheet.Cell("C1").Value = ResourceReportMessages.CLIENT_NAME;
            worksheet.Cell("D1").Value = ResourceReportMessages.SERVICE_NAME;
            worksheet.Cell("E1").Value = ResourceReportMessages.AMOUNT;
            worksheet.Cell("F1").Value = ResourceReportMessages.PAYMENT_METHOD;
            worksheet.Cell("G1").Value = ResourceReportMessages.STATUS;

            worksheet.Cells("A1:G1").Style.Font.Bold = true;
            worksheet.Cells("A1:G1").Style.Fill.BackgroundColor = XLColor.FromHtml("#F5C2B6");
            worksheet.Cells("A1:G1").Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        }
    }
}
