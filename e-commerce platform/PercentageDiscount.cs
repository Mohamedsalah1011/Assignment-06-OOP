using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace e_commerce_platform
{
    internal class PercentageDiscount : Discount
    {
        public decimal Percentage;
        public PercentageDiscount(decimal percent) { Percentage = percent; }
        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            return price * quantity * (Percentage / 100);
        }
    }
}
