using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bike_Demka
{
    // класс для работы с продуктом
    public partial class Product
    {
        public decimal FinalPrice => Price * (100m - Discount) / 100m;

        public bool HasDiscount => Discount > 0;

        public bool LargeDiscount => Discount > 12;

        public string PhotoPath
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Image))
                    return "/Images/picture.png";

                string fileName = System.IO.Path.GetFileName(Image);

                string path = System.IO.Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Images",
                    fileName);

                if (System.IO.File.Exists(path))
                    return new Uri(path).AbsoluteUri;

                string defaultPath = System.IO.Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Images",
                    "picture.png");

                if (System.IO.File.Exists(defaultPath))
                    return new Uri(defaultPath).AbsoluteUri;

                return null;
            }
        }
    }
}