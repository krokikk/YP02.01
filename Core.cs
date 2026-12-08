using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bike_Demka
{
    internal class Core
    {
        public static PR2_demkaEntities Context = new PR2_demkaEntities();

        public static User user { get; set; }
    }
}
