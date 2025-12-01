namespace Core.Common
{
    public static class Constain
    {

        public static class DateTimeFormat
        {
            public const string DayMonthYear = "dd-MM-yyyy";
            public const string HourMinuteSecond = "hh:mm:ss tt";
            public const string DateAndTime = "dd-MM-yyyy lúc hh:mm:ss tt";
        }
        public static class CorePaging
        {
            /// <summary>
            /// số trang
            /// </summary>
            public const int PAGE_INDEX = 1;
            /// <summary>
            ///  số lượng trang
            /// </summary>
            public const int PAGE_SIZE = 20;
            /// <summary>
            /// tổng số bản ghi
            /// </summary>
            public const bool COUNT_DATA = true;
            /// <summary>
            /// sắp xếp theo thứ tự tăng dần
            /// </summary>
            public const string SORT_DIRECTION = "asc";
        }
        public static class RoleConstain
        {
            public const string Roles = "vai trò";
        }

        public static class UserConstain
        {
            public const string User = "Người dùng";
            public const string Username = "Tên đăng nhập";
            public const string Password = "Tên đăng nhập";
            public const string Email = "Email";
            public const string PhoneNumber = "Số điện thoại";
        }

        public static class AdminConstain
        {
            public const string Admin = "Quản trị viên";
        }

        public static class CoreClaimType
        {
            public const string ADMIN = "admin";
            /// <summary>
            /// Phân quyền role
            /// </summary>
            public const string Permission = "Permissions";
            /// <summary>
            /// quản trị viên cấp cao
            /// </summary>
            public const string IsSuperAdmin = "IsSuperAdmin";
            /// <summary>
            /// quản trị viên
            /// </summary>
            public const string IsAdmin = "IsAdmin";
            /// <summary>
            /// ID người dùng
            /// </summary>
            public const string UserId = "UserId";
            /// <summary>
            /// Số điện thoại
            /// </summary>
            public const string PhoneNumber = "PhoneNumber";
            /// <summary>
            /// Email người dùng
            /// </summary>
            public const string Email = "Email";
            /// <summary>
            /// Tên người dùng
            /// </summary>
            public const string FullName = "FullName";
            /// <summary>
            /// Tên đăng nhập
            /// </summary>
            public const string UserName = "UserName";

        }
        public static class LoginProvider
        {
            public const string Web = "Web";
        }
        public static class Auth
        {
            /// <summary>
            /// Access Token
            /// </summary>
            public const string AccessToken = "Access";

            /// <summary>
            /// Refresh Token
            /// </summary>
            public const string RefreshToken = "Refresh";
        }
    }
}
