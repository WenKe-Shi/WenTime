namespace WenTime.Core.Enums
{
    /// <summary>
    /// 用户类型常量
    /// </summary>
    public static class UserType
    {
        /// <summary>
        /// 超级管理员 - 拥有所有系统权限，包括管理其他管理员
        /// </summary>
        public const string SuperAdmin = "SuperAdmin";

        /// <summary>
        /// 管理员 - 拥有管理普通用户的权限
        /// </summary>
        public const string Admin = "Admin";

        /// <summary>
        /// 普通用户 - 拥有基本系统功能的使用权限
        /// </summary>
        public const string User = "User";
    }
} 