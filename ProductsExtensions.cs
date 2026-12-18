using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TypicalProject
{
    public partial class products
    {
        public string PhotoPath =>
            string.IsNullOrEmpty(photo)
            ? null
            : System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "Resources", "Photos", photo);

    }
}
