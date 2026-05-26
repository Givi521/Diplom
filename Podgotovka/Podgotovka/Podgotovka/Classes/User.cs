using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Podgotovka.Classes
{
    internal class User
    {
        public static Пользователь LastUser { get; set; }
        public static Пользователь GetUser(string login, string password)
        {
            LastUser = DB.Context.Пользователь
                .Where(u => u.Логин == login && u.Пароль == password)
                .FirstOrDefault();
            return LastUser;
        }
    }
}