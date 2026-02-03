using Barber.Domain.Entities;
using Barber.Domain.Enums;
using Barber.Domain.Filters;
using Barber.Domain.Repositories.Billings;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace Barber.Infrastructure.DataAccess.Repositories
{//repositório que vai guardar as informações antes de salvar
    internal class BillingsRepository : IBillingsWriteOnlyRepository, IBillingsReadOnlyRepository, IBillingsUpdateOnlyRepository
    {
        private readonly BarberDbContext _dbContext;

        public BillingsRepository(BarberDbContext dbContext)//puxa a configuração de acesso do banco de dados do injetor de dependências
        {
            _dbContext = dbContext;
        }

        public async Task Add(Billing billing)
        {
            await _dbContext.Billings.AddAsync(billing);//adiciona a entidade billing no DbContext de forma assincrona, ainda precisa ser salvo no banco de dados via UnitOfWork
        }

        public async Task<List<Billing>> GetAll(FiltersGetAll filters)
        {
            var query = _dbContext.Billings.AsNoTracking();//faz uma cópia do banco de dados, para separar o que é desejado e devolver como resposta

            if (filters.DateMonth is not null)
            {
                var date = (DateTime)filters.DateMonth;
                var daysInMonth = DateTime.DaysInMonth(year: date.Year, month: date.Month);

                var start = new DateTime(year: date.Year, month: date.Month, day: 1);
                var end = new DateTime(year: date.Year, month: date.Month, day: daysInMonth, hour: 23, minute: 59, second: 59);

                query = query.Where(q => q.Date <= start && q.Date >= end);
            }

            if (filters.CreateDateMonth is not null)
            {
                var date = (DateTime)filters.CreateDateMonth;
                var daysInMonth = DateTime.DaysInMonth(year: date.Year, month: date.Month);

                var start = new DateTime(year: date.Year, month: date.Month, day: 1);
                var end = new DateTime(year: date.Year, month: date.Month, day: daysInMonth, hour: 23, minute: 59, second: 59);

                query = query.Where(q => q.Date <= start && q.Date >= end);
            }

            if (filters.Status is not null)
            {
                var status = filters.Status;
                query = query.Where(q => q.Status == status);
            }

            if (filters.Order is not null)
            {
                switch (filters.Order)
                {
                    case OrderGetAll.CreatedAt:
                        query = query.OrderByDescending(q => q.CreatedAt).ThenBy(q => q.BarberName);
                        break;

                    case OrderGetAll.ClientName:
                        query = query.OrderBy(q => q.ClientName).ThenBy(q => q.Date);
                        break;

                    case OrderGetAll.BarberName:
                        query = query.OrderBy(q => q.BarberName).ThenBy(q => q.Date);
                        break;

                    case OrderGetAll.Date:
                        query = query.OrderBy(q => q.Date).ThenBy(q => q.BarberName);
                        break;
                }
            }
            else
            {
                query = query.OrderByDescending(q => q.CreatedAt).ThenBy(q => q.BarberName);
            }

            int page = 0;
            int pageSize = 20;

            if (filters.Page is not null)
                page = (int)filters.Page;

            if (filters.BillingsForPage is not null)
                pageSize = (int)filters.BillingsForPage;

            query = query.Skip(page * pageSize).Take(pageSize);

            return await query.ToListAsync();
        }

        async Task<Billing?> IBillingsReadOnlyRepository.GetById(Guid id)
        {
            return await _dbContext.Billings.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);
        }

        async Task<Billing?> IBillingsUpdateOnlyRepository.GetById(Guid id)
        {
            return await _dbContext.Billings.FirstOrDefaultAsync(b => b.Id == id);
        }

        public void Update(Billing billing)
        {
            _dbContext.Billings.Update(billing);
        }

        public async Task<bool> Delete(Guid id)
        {
            var billing = await _dbContext.Billings.FirstOrDefaultAsync(b => b.Id == id);

            if (billing is null) 
            {
                return false; 
            }

            _dbContext.Billings.Remove(billing);

            return true;
        }

        public async Task<List<Billing>> FilterByWeek(int week, int year)
        {
            DateTime weekStart = ISOWeek.ToDateTime(year, week, DayOfWeek.Monday);
            DateTime weekEnd = weekStart.AddDays(7).AddTicks(-1);

            return await _dbContext.Billings.AsNoTracking().Where(b => b.Date >= weekStart && b.Date <= weekEnd).OrderBy(b => b.Date).ThenBy(b => b.BarberName).ToListAsync();
        }
    }
}
