using System;
using System.Collections.Generic;

namespace WenTime.Application.DTOS
{
    public class StudyStatisticsBean
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalStudyMinutes { get; set; }
        public int TotalDays { get; set; }
        public int CompletedDays { get; set; }
        public int StreakDays { get; set; }
        public double AverageMinutesPerDay { get; set; }
        public Dictionary<string, int> SubjectMinutes { get; set; } = new Dictionary<string, int>();
    }
} 