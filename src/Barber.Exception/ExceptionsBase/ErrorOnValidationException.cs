using System.Net;

namespace Barber.Exception.ExceptionsBase
{
    public class ErrorOnValidationException : BarberException
    {
        private readonly List<string> _errors;


        public ErrorOnValidationException(List<string> errorMessages) : base(string.Empty)
        {
            _errors = errorMessages;
        }

        public override List<string> GetErrors()
        {
            return _errors;
        }
    }
}
