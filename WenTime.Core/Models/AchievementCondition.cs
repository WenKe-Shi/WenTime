namespace WenTime.Core.Models
{
    /// <summary>
    /// 成就条件结构体
    /// </summary>
    public struct AchievementCondition
    {
        /// <summary>
        /// 成就条件类型
        /// </summary>
        public AchievementConditionType ConditionType { get; set; }
        
        /// <summary>
        /// 目标值
        /// </summary>
        public int TargetValue { get; set; }
        
        /// <summary>
        /// 科目代码（仅对SUBJECT_MINUTES类型有效）
        /// </summary>
        public string SubjectCode { get; set; }
        
        /// <summary>
        /// 成就等级
        /// </summary>
        public int Level { get; set; }
        
        /// <summary>
        /// 构造函数
        /// </summary>
        public AchievementCondition(AchievementConditionType conditionType, int targetValue, string subjectCode = null, int level = 1)
        {
            ConditionType = conditionType;
            TargetValue = targetValue;
            SubjectCode = subjectCode;
            Level = level;
        }
        
        /// <summary>
        /// 生成成就描述
        /// </summary>
        public string GenerateDescription()
        {
            switch (ConditionType)
            {
                case AchievementConditionType.STREAK_DAYS:
                    return $"连续学习{TargetValue}天";
                
                case AchievementConditionType.TOTAL_DAYS:
                    return $"累计学习{TargetValue}天";
                
                case AchievementConditionType.SUBJECT_MINUTES:
                    return $"{SubjectCode}科目累计学习{TargetValue}分钟";
                
                case AchievementConditionType.TOTAL_MINUTES:
                    return $"累计学习{TargetValue}分钟"; ;

                case AchievementConditionType.DAILY_MINUTES:
                    return $"单日学习{TargetValue}分钟";

                default:
                    return "未知成就";
            }
        }
    }
} 