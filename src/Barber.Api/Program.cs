using Barber.Api.Filters;
using Barber.Application;
using Barber.Domain.Repositories.Billings;
using Barber.Infrastructure;
using Barber.Infrastructure.DataAccess.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//builder.Services é onde se encontra a função que configura a injeção de dependencia, e o AddInfrastructure é a função de extensão criada para fazer a injeção de dependencia do banco de dados sem que o projeto de infra seja utilizado pelo projeto de API
builder.Services.AddInfrastructure(builder.Configuration);//builder.Configuration é de onde vamos extrair os dados inseridos no appsettings
builder.Services.AddApplication();

builder.Services.AddMvc(options => options.Filters.Add(typeof(ExceptionFilter)));//builder.Services.AddMvc() adiciona o filtros, dentro do () nós configuramos o filtro de exceções

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
