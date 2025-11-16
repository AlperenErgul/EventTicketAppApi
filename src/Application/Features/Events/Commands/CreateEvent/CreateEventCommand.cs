using System;
using Application.Common.Responses;
using Application.DTOs.Events;
using MediatR;

namespace Application.Features.Events.Commands.CreateEvent
{
    public class CreateEventCommand : IRequest<ApiResponse<EventDto>>
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Location { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Price { get; set; }
        public int Capacity { get; set; }
        public Guid OrganizerId { get; set; }
    }
}