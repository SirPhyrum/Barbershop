using Barber.Application.UseCases.Billings.Delete;
using Barber.Application.UseCases.Billings.GetAll;
using Barber.Application.UseCases.Billings.GetById;
using Barber.Application.UseCases.Billings.Register;
using Barber.Application.UseCases.Billings.Update;
using Barber.Communication.Enums;
using Barber.Communication.Requests;
using Barber.Communication.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace Barber.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BillingController : ControllerBase
    {
        [HttpPost]
        [ProducesResponseType(typeof(ResponseRegisterBillingJson), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Register(
            [FromBody] RequestBillingJson request,//recebe a request do body da requisição
            [FromServices] IRegisterBillingUseCase useCase)//recebe o useCase do services via injeção de dependência
        {
            var response = await useCase.Excecute(request);//executa a função do useCase

            return Created(string.Empty, response);//devolve a resposta da função Execute, o string.Empty fica no parâmetro que retorna a URL de resposta, que no caso não está em uso
        }

        [HttpPut]//deixei como método PUT para conseguir passar todas as informações no body
        [ProducesResponseType(typeof(ResponseShortBillingJson), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> GetAll(
        [FromHeader] RequestFiltersGetAllJson request,
        [FromServices] IGetAllBillingUseCase useCase)
        {
            var response = await useCase.Execute(request);

            if (response.Billings.Count != 0)
                return Ok(response);

            return NoContent();
        }

        [HttpGet]
        [Route("{id}")]
        [ProducesResponseType(typeof(ResponseBillingJson), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById([FromRoute] Guid id, [FromServices]IGetByIdBillingUseCase useCase)
        {
            var response = await useCase.Excecute(id);

            if (response is null) 
                return NotFound(); 
            
            return Ok(response);
        }

        [HttpPut]
        [Route("{id}")]
        [ProducesResponseType(typeof(ResponseErrorJson),StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Update([FromBody] RequestBillingUpdateJson request, [FromRoute] Guid id, [FromServices]IUpdateBillingUseCase useCase)
        {
            await useCase.Execute(id, request);

            return NoContent();
        }

        [HttpDelete]
        [Route("{id}")]
        [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Delete([FromRoute]Guid id, [FromServices] IDeleteBillingJson useCase)
        {
            await useCase.Execute(id);

            return NoContent();
        }
    }
}
