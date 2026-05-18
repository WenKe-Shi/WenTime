using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WenTime.Application.DTOS
{
    public class WeeklyStudyReportBean
    {
        //打卡记录
        public int Total { get; set; }
        //周几
        public string DayInWeek { get; set; }
    }
}
