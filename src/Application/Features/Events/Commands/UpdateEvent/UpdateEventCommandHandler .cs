using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Common.Interfaces;
using Application.Common.Responses;
using Application.DTOs.Events;
using Application.Exceptions;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Events.Commands.UpdateEvent
{
    public class UpdateEventCommandHandler : IRequestHandler<UpdateEventCommand, ApiResponse<EventDto>>
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public UpdateEventCommandHandler(IApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ApiResponse<EventDto>> Handle(UpdateEventCommand request, CancellationToken cancellationToken)
        {
            var entity = await _context.Events.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (entity == null)
            {
                throw new NotFoundException("Event Not Found");
            }

            if (request.Title is not null) entity.Title = request.Title;
            if (request.Description is not null) entity.Description = request.Description;
            if (request.Location is not null) entity.Location = request.Location;
            if (request.StartDate.HasValue) entity.StartDate = request.StartDate.Value;
            if (request.EndDate.HasValue) entity.EndDate = request.EndDate.Value;
            if (request.Price.HasValue) entity.Price = request.Price.Value;
            if (request.Capacity.HasValue) entity.Capacity = request.Capacity.Value;

            await _context.SaveChangesAsync(cancellationToken);

            var response = _mapper.Map<EventDto>(entity);

            return ApiResponse<EventDto>.SuccessResponse(response, "Event updated successfuly.");
        }
    }
}