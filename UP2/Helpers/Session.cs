namespace UP2
{
    public static class RoleNames
    {
        public const string Guest = "Гость";
        public const string Client = "Авторизированный клиент";
        public const string Manager = "Менеджер";
        public const string Administrator = "Администратор";
    }

    public static class Session
    {
        public static string FullName { get; private set; } = "Гость";

        public static string RoleName { get; private set; } = RoleNames.Guest;

        public static bool IsManager => RoleName == RoleNames.Manager;

        public static bool IsAdministrator => RoleName == RoleNames.Administrator;

        // Поиск, сортировка и фильтрация доступны менеджеру и администратору
        public static bool CanSearchAndFilter => IsManager || IsAdministrator;

        // Добавлять, редактировать и удалять может только администратор
        public static bool CanEdit => IsAdministrator;

        public static bool CanViewOrders => IsManager || IsAdministrator;

        public static void SignIn(string fullName, string roleName)
        {
            FullName = fullName;
            RoleName = roleName;
        }

        public static void SignInAsGuest()
        {
            FullName = "Гость";
            RoleName = RoleNames.Guest;
        }

        public static void SignOut()
        {
            SignInAsGuest();
        }
    }
}