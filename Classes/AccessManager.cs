namespace App_dem.Classes
{
    internal class AccessManager
    {
        public static bool isAdmin()
        {
            return User.lastUser != null && User.lastUser.Роль == "Администратор";
        }

        public static bool isManager()
        {
            return User.lastUser != null && User.lastUser.Роль == "Менеджер";
        }

        public static bool isClient()
        {
            return User.lastUser != null && User.lastUser.Роль == "Авторизированный клиент";
        }

        public static bool canOpenClient()
        {
            return isClient() || isManager() || isAdmin();
        }

        public static bool canOpenManager()
        {
            return isManager() || isAdmin();
        }

        public static bool canOpenAdmin()
        {
            return isAdmin();
        }

        public static bool canOpenOrders()
        {
            return isManager() || isAdmin();
        }
    }
}
