using System.Collections.Generic;
using Application.Common.Responses;
using EventTicketAppApi.Domain.Entities;
using MediatR;

namespace Application.Features.Events.Queries.GetEventList
{
    public class GetEventListQuery : IRequest<ApiResponse<List<Event>>>
    {
        
    }
}