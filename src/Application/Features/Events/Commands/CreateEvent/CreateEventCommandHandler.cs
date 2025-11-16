using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Common.Interfaces;
using Application.Common.Responses;
using Application.DTOs.Events;
using AutoMapper;
using EventTicketAppApi.Domain.Entities;
using MediatR;

namespace Application.Features.Events.Commands.CreateEvent
{
    public class CreateEventCommandHandler : IRequestHandler<CreateEventCommand, ApiResponse<EventDto>>
    {

        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public CreateEventCommandHandler(IApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ApiResponse<EventDto>> Handle(CreateEventCommand request, CancellationToken cancellationToken)
        {
            var entity = _mapper.Map<Event>(request);
            
            // RowVersion için başlangıç değeri (PostgreSQL için 8 byte)
            entity.RowVersion = new byte[8];

            await _context.Events.AddAsync(entity, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            var organizer = await _context.Users.FindAsync(new object[] { entity.OrganizerId }, cancellationToken);

            var dto = _mapper.Map<EventDto>(entity);

            if (organizer != null)
            {
                dto.OrganizerFullName = organizer.FullName;
            }

            return ApiResponse<EventDto>.SuccessResponse(dto, "Event created successfully.");
        }
    }
}