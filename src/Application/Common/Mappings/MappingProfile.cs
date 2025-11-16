using Application.DTOs.Events;
using Application.Features.Events.Commands.CreateEvent;
using AutoMapper;
using EventTicketAppApi.Domain.Entities;

namespace Application.Common.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateEventCommand, Event>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.TicketSold, opt => opt.MapFrom(src => 0))
                .ForMember(dest => dest.RowVersion, opt => opt.Ignore());

            CreateMap<Event, EventDto>()
            .ForMember(dest => dest.OrganizerFullName, opt => opt.MapFrom(src => src.Organizer != null ? src.Organizer.FullName : string.Empty))
            .ForMember(dest => dest.RowVersion, opt => opt.MapFrom(src => src.RowVersion != null ? Convert.ToBase64String(src.RowVersion) : string.Empty));
        }
    }
}