using Barber.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Barber.Infrastructure.DataAccess
{
    internal class UnitOfWork : IUnitOfWork
    {
        private readonly BarberDbContext _dbContext;
        public UnitOfWork(BarberDbContext dbContext)//puxa a configuração de acesso do banco de dados do injetor de dependências
        {
            _dbContext = dbContext;
        }

        public async Task Commit() => await _dbContext.SaveChangesAsync();//salva tudo o que foi feito no cenário do banco de dados
    }
}
