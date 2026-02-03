namespace Barber.Application.UseCases.Billings.Delete
{
    public interface IDeleteBillingJson
    {
        Task Execute(Guid id);
    }
}
