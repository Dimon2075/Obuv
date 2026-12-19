using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obuv
{
    public static class AppData
    {
        public static ObuvDBEntities Context { get; } = new ObuvDBEntities();
        public static Users CurrentUser { get; set; }
    }
}
