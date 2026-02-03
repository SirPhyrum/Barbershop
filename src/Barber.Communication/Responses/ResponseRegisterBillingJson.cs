namespace Barber.Communication.Responses
{
    public class ResponseRegisterBillingJson
    {
        public DateTime Date { get; set; }
        public string BarberName { get; set; } = string.Empty;
        public string ClientName { get; set; } = string.Empty;
        public string ServiceName { get; set; } = string.Empty;

    }
}
