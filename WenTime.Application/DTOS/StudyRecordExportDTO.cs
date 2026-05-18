using System;
using System.Collections.Generic;

namespace WenTime.Application.DTOS
{
    public class StudyRecordExportDTO
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalStudyMinutes { get; set; }
        public int TotalDays { get; set; }
        public int CompletedDays { get; set; }
        public double AverageMinutesPerDay { get; set; }
        public List<StudyRecordExportItemDTO> Records { get; set; } = new List<StudyRecordExportItemDTO>();
    }

    public class StudyRecordExportItemDTO
    {
        public DateTime? StudyDate { get; set; }
        public string SubjectName { get; set; }
        public int StudyMinutes { get; set; }
        public string Content { get; set; }
    }
} 