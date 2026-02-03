using Barber.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Barber.Infrastructure.DataAccess
{
    internal class BarberDbContext : DbContext
    {
        public DbSet<Billing> Billings { get; set; }//a variável DbSet é o que vai dar acesso ao banco de dados, e o nome dessa variável deve ser exatamente igual ao da tabela. O DbSet funciona como uma lista, e usa as mesmas funções

        public BarberDbContext(DbContextOptions options) : base(options)//DbContextOptions é configurado pela função optionsBuilder. Esse construtor pega o options builder do BarberDbContext e usa ele como referência ao DbContext via herança, de tal forma que tudo oq é alterado no BarberDbContext vai direto para o DbContext
        {
            
        }

        //sobrescreve a função para mudar o jeito que o ID é lido, no caso um GUID vai ser lido como binary
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Billing>(entity =>
            {
                entity.ToTable("billings");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id)
                      .HasColumnName("Id")
                      .HasColumnType("binary(16)")
                      .IsRequired();
            });
        }
    }
}