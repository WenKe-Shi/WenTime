using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WenTime.Application.DTOS
{
    public class TomotaStatisticsBean
    {

        /// <summary>
        /// 今日番茄钟打卡次数
        /// </summary>
        public int TodayTomatoStreakCount { get; set; }

        /// <summary>
        /// 今日番茄钟打卡分钟数
        /// </summary>
        public int TodayTomatoStreakMinutes { get; set; }

        /// <summary>
        /// 番茄钟总打卡次数
        /// </summary>
        public int TotalTomatoStreakCount { get; set; }

        /// <summary>
        /// 番茄钟打卡总分钟数
        /// </summary>
        public int TotalTomatoStreakMinutes { get; set; }
    }
}
