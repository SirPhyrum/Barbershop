using Barber.Domain.Enums;

namespace Barber.Domain.Filters
{
    public class FiltersGetAll
    {
        //parâmetros de filtro, se não for especificado vai mostrar tudo
        public DateTime? DateMonth { get; set; }
        public DateTime? CreateDateMonth { get; set; }
        public Status? Status { get; set; }

        //parâmetro de ordenação, se não for especificado vai ordenar por data de criação de forma decrescente 
        public OrderGetAll? Order { get; set; } = 0;

        //parâmetro de paginação, se não for especificado, vai mostrar 20 resultados e começar do começo
        public int? Page { get; set; } = 0;
        public int? BillingsForPage { get; set; } = 20;

    }
}
