using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bike_Demka
{
    internal class Core
    {
        public static PR4BuildingMaterialsEntities1 Context = new PR4BuildingMaterialsEntities1();

        public static User user { get; set; }
    }
}
