using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.DTOs.EmailQueues
{
    public class EmailQueueDto
    {
        public Guid Id { get; set; }
        public string ToEmail { get; set; } = null!;
        public string Subject { get; set; }
        public string Body { get; set; } = null!;
        public string Status { get; set; } = null!;
        public DateTime? SentAt { get; set; }
    }
}