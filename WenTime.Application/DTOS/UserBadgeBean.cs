using System;

namespace WenTime.Application.DTOS
{
    public class UserBadgeBean:BaseDTO
    {
        public int UserId { get; set; }
        public int BadgeId { get; set; }
        public string BadgeName { get; set; }
        public string BadgeDescription { get; set; }
        public string BadgeIconUrl { get; set; }
        public int? BadgeLevel { get; set; }
        public int BadgeProgressPercentage { get; set; }
        public string BadgeConditionType { get; set; }
        public int BadgeConditionValue { get; set; }
        public BadgeBean Badge { get; set; }
        public int CurrentProgress { get; set; }
        public string AcquiredDate { get; set; }
    }
} 