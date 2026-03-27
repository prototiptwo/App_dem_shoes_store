using System.Linq;
using App_dem.Model;

namespace App_dem.Classes
{
    internal class User
    {
        public static Пользователь lastUser;

        public static Пользователь getUser(string login, string password)
        {
            lastUser = DataBase.Context.Пользователь
                .Where(u => u.Логин == login && u.Пароль == password)
                .FirstOrDefault();

            return lastUser;
        }

        public static void logout()
        {
            lastUser = null;
        }
    }
}
