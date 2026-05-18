using System.Net;

namespace WenTime.Core.Exceptions
{
    /// <summary>
    /// 业务逻辑异常
    /// </summary>
    public class BusinessLogicException : ApiException
    {
        /// <summary>
        /// 创建业务逻辑异常
        /// </summary>
        /// <param name="message">错误消息</param>
        public BusinessLogicException(string message) 
            : base(message, HttpStatusCode.BadRequest, "BusinessLogicError")
        {
        }
        
        /// <summary>
        /// 创建业务逻辑异常
        /// </summary>
        /// <param name="message">错误消息</param>
        /// <param name="errorCode">错误代码</param>
        public BusinessLogicException(string message, string errorCode) 
            : base(message, HttpStatusCode.BadRequest, errorCode)
        {
        }
    }
} 