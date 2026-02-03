using Barber.Communication.Enums;

namespace Barber.Communication.Responses
{
    public class ResponseShortBillingJson//na hora de mostrar no relatório, se o serviço está como aprovado o valor vai ficar em verde, mas se for cancelado, no lugar do valor nós vamos deixar vermelhor e colocar "cancelado" ao lado
    {
        public Guid Id { get; set; }
        public DateTime Date { get; set; }
        public string BarberName { get; set; } = string.Empty;
        public string ClientName { get; set; } = string.Empty;
        public string ServiceName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public Status Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
