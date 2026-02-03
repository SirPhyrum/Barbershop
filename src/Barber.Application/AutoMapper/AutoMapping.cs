using AutoMapper;
using Barber.Communication.Requests;
using Barber.Communication.Responses;
using Barber.Domain.Entities;
using Barber.Domain.Filters;

namespace Barber.Application.AutoMapper
{
    public class AutoMapping : Profile
    {
        public AutoMapping()
        {
            RequestToEntity();
            EntityToResponse();
        }

        private void RequestToEntity()
        {
            CreateMap<RequestBillingJson, Billing>();
            CreateMap<RequestBillingUpdateJson, Billing>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null && (srcMember is not string s || !string.IsNullOrWhiteSpace(s))));
            CreateMap<RequestFiltersGetAllJson, FiltersGetAll>();
        }

        private void EntityToResponse()
        {
            CreateMap<Billing, ResponseRegisterBillingJson>();
            CreateMap<Billing, ResponseShortBillingJson>();
            CreateMap<Billing, ResponseBillingJson>();
        }
    }
}
