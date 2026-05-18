using System;
using System.Collections.Generic;

namespace WenTime.Application.DTOS
{
    /// <summary>
    /// 打卡记录搜索结果
    /// </summary>
    public class StudyRecordSearchResultBean
    {
        /// <summary>
        /// 总记录数
        /// </summary>
        public int TotalRecords { get; set; }
        
        /// <summary>
        /// 总页数
        /// </summary>
        public int TotalPages { get; set; }
        
        /// <summary>
        /// 当前页码
        /// </summary>
        public int CurrentPage { get; set; }
        
        /// <summary>
        /// 记录列表
        /// </summary>
        public List<StudyRecordDetailBean> Records { get; set; } = new List<StudyRecordDetailBean>();
    }
} 