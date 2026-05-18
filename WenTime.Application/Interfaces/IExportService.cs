using System.Threading.Tasks;
using WenTime.Application.DTOS;

namespace WenTime.Application.Interfaces
{
    /// <summary>
    /// 导出服务接口
    /// </summary>
    public interface IExportService
    {
        /// <summary>
        /// 导出数据为CSV格式
        /// </summary>
        /// <param name="data">导出的学习记录数据</param>
        /// <returns>CSV字节数组</returns>
        Task<byte[]> ExportToCsvAsync(StudyRecordExportDTO data);
        
        /// <summary>
        /// 导出数据为JSON格式
        /// </summary>
        /// <param name="data">导出的学习记录数据</param>
        /// <returns>JSON字符串</returns>
        Task<string> ExportToJsonAsync(StudyRecordExportDTO data);
    }
} 