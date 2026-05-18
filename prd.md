考研打卡API项目

针对考研打卡微信小程序提供API服务。

StudyRecords对应打卡记录表
StudyPlan对应打卡计划表
Subject对应科目表
User对应用户表

需要在现有项目的基础上帮我补充下面功能：

完善StudyPlan部分逻辑：
1，IsActive可以通过EndDate来判断，如果EndDate小于当前系统日期，可以更新StudyPlan.IsActive=False
2, 查询StudyPlan时帮我完善ProgressPercentage，CompletedMinutes，IsCompleted，SubjectName字段的赋值



