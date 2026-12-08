using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bike_Demka
{
    public partial class Product
    {
        public double FinalPrice => Price * (100 - Sale) / 100.0;
        public bool HasDiscount => Sale > 0;
        public bool LargeDiscount => Sale > 15;

        public string PhotoPath
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Image))
                    return "/images/picture.png";

                string photo = Image.Replace('\\', '/');
                string path = System.IO.Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    photo.Replace('/', System.IO.Path.DirectorySeparatorChar));

                if (System.IO.File.Exists(path))
                    return new Uri(path).AbsoluteUri;

                if (photo.StartsWith("images/", StringComparison.OrdinalIgnoreCase))
                    return "/" + photo;

                return "/images/" + photo;
            }
        }

    }
}


