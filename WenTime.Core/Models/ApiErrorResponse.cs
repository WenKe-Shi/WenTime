using System;
using System.Collections.Generic;

namespace WenTime.Core.Models
{
    public class ApiErrorResponse
    {
        public string ErrorCode { get; set; }
        public string Message { get; set; }
        public List<string> Details { get; set; } = new List<string>();
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string TraceId { get; set; }
    }
} 