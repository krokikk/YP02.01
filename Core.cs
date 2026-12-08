using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bike_Demka
{
    internal class Core
    {
        public static PR2_DemkaToysEntities Context = new PR2_DemkaToysEntities();

        public static User user { get; set; }
    }
}
