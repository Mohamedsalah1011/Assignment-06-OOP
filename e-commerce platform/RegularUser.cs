using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace e_commerce_platform
{
    internal class RegularUser : User
    {
        public override Discount GetDiscount() => new PercentageDiscount(5);
    }
}
