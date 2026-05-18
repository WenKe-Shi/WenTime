using MediatR;
using System;
using WenTime.Application.DTOS;

namespace WenTime.Application.StudyRecords.Queries
{
    public class ExportStudyRecordsQuery : IRequest<StudyRecordExportDTO>
    {
        public int UserId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string ExportFormat { get; set; } = "json"; // 可选值: json, csv, excel, pdf
    }
} 