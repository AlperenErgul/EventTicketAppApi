using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Application.Common.Interfaces;
using Application.Common.Responses;
using EventTicketAppApi.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Events.Queries.GetEventList
{
    public class GetEventListQueryHandler : IRequestHandler<GetEventListQuery, ApiResponse<List<Event>>>
    {
        private readonly IApplicationDbContext _context;

        public GetEventListQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<List<Event>>> Handle(GetEventListQuery request, CancellationToken cancellationToken)
        {
            var events = await _context.Events.ToListAsync(cancellationToken);
            return ApiResponse<List<Event>>.SuccessResponse(events);
        }
    }
}