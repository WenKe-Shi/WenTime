namespace WenTime.Core.Enums
{
    /// <summary>
    /// 用户状态类型常量
    /// </summary>
    public static class UserStatusType
    {
        /// <summary>
        /// 活跃状态 - 用户可以正常登录和使用系统功能
        /// </summary>
        public const string Active = "Active";

        /// <summary>
        /// 非活跃状态 - 用户账户创建但未激活或暂时停用
        /// </summary>
        public const string Inactive = "Inactive";

        /// <summary>
        /// 锁定状态 - 用户账户被管理员锁定，无法登录
        /// </summary>
        public const string Locked = "Locked";
    }
} 