using Barber.Application.AutoMapper;
using Barber.Application.UseCases.Billings.Delete;
using Barber.Application.UseCases.Billings.GetAll;
using Barber.Application.UseCases.Billings.GetById;
using Barber.Application.UseCases.Billings.Register;
using Barber.Application.UseCases.Billings.Reports.Excel;
using Barber.Application.UseCases.Billings.Update;
using Microsoft.Extensions.DependencyInjection;


namespace Barber.Application
{
    public static class DependencyInjectionExtension
    {
        public static void AddApplication(this IServiceCollection services)
        {
            AddUseCases(services);
            AddAutoMapper(services);
        }

        private static void AddUseCases(IServiceCollection services)
        {
            services.AddScoped<IRegisterBillingUseCase, RegisterBillingUseCase>();
            services.AddScoped<IGetAllBillingUseCase, GetAllBillingUseCase>();
            services.AddScoped<IGetByIdBillingUseCase, GetByIdBillingUseCase>();
            services.AddScoped<IUpdateBillingUseCase, UpdateBillingUseCase>();
            services.AddScoped<IDeleteBillingJson, DeleteBillingJson>();

            services.AddScoped<IReportBillingsExcelUseCase, ReportBillingsExcelUseCase>();
            services.AddScoped<IReportBillingsPdfUseCase, ReportBillingsPdfUseCase>();
        }

        private static void AddAutoMapper(IServiceCollection services)//configura o automapper na injeção de dependência, deixando a classe AutoMapping como o profile de configuração
        {
            services.AddAutoMapper(config => config.AddProfile<AutoMapping>());
        }
    }
}
