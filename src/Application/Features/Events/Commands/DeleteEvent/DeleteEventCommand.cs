using System;
using Application.Common.Responses;
using MediatR;

namespace Application.Features.Events.Commands.DeleteEvent
{
    public class DeleteEventCommand : IRequest<ApiResponse<Guid>>
    {
        public Guid Id { get; set; }
    }
}