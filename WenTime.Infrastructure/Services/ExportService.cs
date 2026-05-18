using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WenTime.Application.DTOS;
using WenTime.Application.Interfaces;

namespace WenTime.Infrastructure.Services
{
    public class ExportService : IExportService
    {
        public async Task<byte[]> ExportToCsvAsync(StudyRecordExportDTO data)
        {
            using var memoryStream = new MemoryStream();
            using var writer = new StreamWriter(memoryStream, Encoding.UTF8);
            
            // 写入CSV头
            await writer.WriteLineAsync("学习日期,科目,学习时长(分钟),学习内容");
            
            // 写入数据行
            foreach (var record in data.Records.OrderBy(r => r.StudyDate))
            {
                var dateStr = record.StudyDate.HasValue ? record.StudyDate.Value.ToString("yyyy-MM-dd") : "未知日期";
                var line = $"{dateStr},{record.SubjectName},{record.StudyMinutes},{EscapeCsvField(record.Content)}";
                await writer.WriteLineAsync(line);
            }
            
            // 写入总结信息
            await writer.WriteLineAsync();
            await writer.WriteLineAsync($"用户:,{data.UserName}");
            await writer.WriteLineAsync($"统计时间范围:,{data.StartDate:yyyy-MM-dd}至{data.EndDate:yyyy-MM-dd}");
            await writer.WriteLineAsync($"总学习时长:,{data.TotalStudyMinutes}分钟");
            await writer.WriteLineAsync($"实际学习天数:,{data.CompletedDays}天");
            await writer.WriteLineAsync($"日均学习时长:,{data.AverageMinutesPerDay:F1}分钟/天");
            
            await writer.FlushAsync();
            return memoryStream.ToArray();
        }
        
        // CSV字段转义 (处理内容中的逗号)
        private string EscapeCsvField(string field)
        {
            if (string.IsNullOrEmpty(field)) return string.Empty;
            
            // 如果字段包含逗号、换行符或双引号，用双引号包围
            if (field.Contains(",") || field.Contains("\"") || field.Contains("\n"))
            {
                // 将字段中的双引号替换为两个双引号
                field = field.Replace("\"", "\"\"");
                // 用双引号包围整个字段
                return $"\"{field}\"";
            }
            
            return field;
        }
        
        public async Task<string> ExportToJsonAsync(StudyRecordExportDTO data)
        {
            // 使用System.Text.Json序列化
            var options = new System.Text.Json.JsonSerializerOptions
            {
                WriteIndented = true
            };
            
            return System.Text.Json.JsonSerializer.Serialize(data, options);
        }
    }
} 