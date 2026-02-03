using Barber.Domain.Enums;

namespace Barber.Domain.Entities
{
    public class Billing
    {
        public Guid Id { get; set; }// var Id = Guid.NewGuid();
        public DateTime Date { get; set; }
        public string BarberName { get; set; } = string.Empty;
        public string ClientName { get; set; } = string.Empty;
        public string ServiceName { get; set;} = string.Empty;
        public decimal Amount { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public Status Status { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

    }
}
