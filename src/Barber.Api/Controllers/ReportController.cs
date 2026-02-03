using Barber.Application.UseCases.Billings.Reports.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;

namespace Barber.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportController : ControllerBase
    {
        [HttpGet("excel")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> GetExcel([FromServices] IReportBillingsExcelUseCase useCase, [FromHeader] int week, [FromHeader] int year)
        {
            byte[] file = await useCase.Excecute(week,year);

            if (file.Length > 0)
                return File(file, MediaTypeNames.Application.Octet, "report.xlsx");//.Octet é a extensão usada para os arquivos fora do escopo, no caso o excel é um deles, por isso é importante escrever a extensão do arquivo no nome dele

            return NoContent();
        }

        [HttpGet("pdf")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> GetPdf([FromServices] IReportBillingsPdfUseCase useCase, [FromHeader] int week, [FromHeader] int year)
        {
            byte[] file = await useCase.Excecute(week,year);

            if (file.Length > 0)
                return File(file, MediaTypeNames.Application.Pdf, "report.pdf");

            return NoContent();
        }
    }
}
