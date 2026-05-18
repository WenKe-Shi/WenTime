using System;

namespace WenTime.Application.DTOS
{
    public class BadgeBean:BaseDTO
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string IconUrl { get; set; }
        public string ConditionType { get; set; }
        public int ConditionValue { get; set; }
        public string SubjectCode { get; set; }
        public int? Level { get; set; }
    }
} 