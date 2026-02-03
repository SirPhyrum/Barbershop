namespace Barber.Exception.ExceptionsBase
{
    public abstract class BarberException : SystemException
    {
        public BarberException(string? message) : base(message)
        {
        }

        public abstract List<string> GetErrors();
    }
}
