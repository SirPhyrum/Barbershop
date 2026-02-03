
using Barber.Domain.Repositories;
using Barber.Domain.Repositories.Billings;
using Barber.Exception;
using Barber.Exception.ExceptionsBase;

namespace Barber.Application.UseCases.Billings.Delete
{
    public class DeleteBillingJson : IDeleteBillingJson
    {
        private readonly IBillingsWriteOnlyRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteBillingJson(IBillingsWriteOnlyRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task Execute(Guid id)
        {
            var delete = await _repository.Delete(id);

            if (!delete)
            {
                throw new NotFoundException(ResourceErrorMessages.ORDER_NOT_FOUND);
            }

            await _unitOfWork.Commit();
        }
    }
}
