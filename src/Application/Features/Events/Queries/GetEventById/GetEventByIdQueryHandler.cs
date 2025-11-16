using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Common.Interfaces;
using Application.Common.Responses;
using Application.Exceptions;
using EventTicketAppApi.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Events.Queries.GetEventById
{
    public class GetEventByIdQueryHandler : IRequestHandler<GetEventByIdQuery, ApiResponse<Event>>
    {

        private readonly IApplicationDbContext _context;

        public GetEventByIdQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<Event>> Handle(GetEventByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _context.Events
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (entity == null)
            {
                throw new NotFoundException("Event Not Found");
            }

            return ApiResponse<Event>.SuccessResponse(entity);
        }
    }
}