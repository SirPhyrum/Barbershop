using Barber.Domain.Repositories;
using Barber.Domain.Repositories.Billings;
using Barber.Infrastructure.DataAccess;
using Barber.Infrastructure.DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Barber.Infrastructure
{
    public static class DependenceInjectionExtension //classe que configura a injeção de dependência para que a api não veja o projeto de infra
    {
        //o this no argumento do construtor torna a função uma função de extensão do argumento que vem logo após, fazendo com que ela se comporte como se estivesse dentro da classe que é o próprio argumento, podendo inclusive ser usado em outros lugares fora dessa classe que declara a função
        public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration) //IServiceCollection é a classe que faz a injeção de dependência
        {
            AddRepositories(services);
            AddDbContext(services, configuration);
        }

        private static void AddRepositories(IServiceCollection services)
        {
            services.AddScoped<IUnitOfWork,  UnitOfWork>();//instancia a unidade de trabalho, cuja função é salvar as alterações feitas no dbContext para o banco de dados
            services.AddScoped<IBillingsWriteOnlyRepository, BillingsRepository>();//instancia o repositório na injeção de dependência de tipo scoped
            services.AddScoped<IBillingsReadOnlyRepository, BillingsRepository>();
            services.AddScoped<IBillingsUpdateOnlyRepository, BillingsRepository>();
        }

        private static void AddDbContext(IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("Connection");

            var version = new Version();
            var serverVersion = new MySqlServerVersion(version);

            services.AddDbContext<BarberDbContext>(config => config.UseMySql(connectionString, serverVersion));//AddDbContext instancia o db context na injeção de dependência, função nativa do entityframework feita para o db context
        }
    }
}
