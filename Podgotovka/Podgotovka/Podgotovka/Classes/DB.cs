using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Podgotovka.Classes
{
    internal class DB
    {
        public static ОбувьEntities Context { get; set; } = new ОбувьEntities();
    }
}