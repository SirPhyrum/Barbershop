using Barber.Communication.Responses;
using Barber.Exception.ExceptionsBase;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Barber.Api.Filters
{
    public class ExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)//função que vai ativar quando ativar o filtro de exceção 
        {
            if(context.Exception is BarberException)
            {
                HandleProjectException(context);
            }
            else
            {
                ThrowUnknowError(context);
            }
        }

        private void HandleProjectException(ExceptionContext context)
        {
            if (context.Exception is ErrorOnValidationException)//confirma que é um ErrorOnValidationException pois precisamos da lista de mensagens dos erros
            {
                var errorOnValidationException = (ErrorOnValidationException)context.Exception;//salva o exception já no formato de ErrorOnValidationException, que é uma excessão atravez de herança

                var errorResponse = new ResponseErrorJson(errorOnValidationException.GetErrors());//salva a lista de erros já no formato de resposta

                context.HttpContext.Response.StatusCode = StatusCodes.Status400BadRequest;//passa o código da resposta pro httpcontext
                context.Result = new BadRequestObjectResult(errorResponse);//configura a resposta da exceção devolvendo a lista e o código de badrequest
            }
            else if(context.Exception is NotFoundException)
            {
                var notFoundException = (NotFoundException)context.Exception;

                var errorResponse = new ResponseErrorJson(notFoundException.GetErrors());

                context.HttpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                context.Result = new BadRequestObjectResult(errorResponse);
            }
            else//else feito por segurança para caso tenhamos um context.Exception que não seja um ErrorOnValidation
            {
                var errorResponse = new ResponseErrorJson(context.Exception.Message);

                context.HttpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                context.Result = new BadRequestObjectResult(errorResponse);
            }
        }
        private void ThrowUnknowError(ExceptionContext context)
        {
            var errorResponse = new ResponseErrorJson("Unknow error");

            context.HttpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Result = new ObjectResult(errorResponse);
        }
    }
}
