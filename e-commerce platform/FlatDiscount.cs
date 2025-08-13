using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace e_commerce_platform
{
    internal class FlatDiscount : Discount
    {

        public decimal FlatAmount;
        public FlatDiscount(decimal amount) { FlatAmount = amount; }
        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            return FlatAmount * quantity;
        }


    }
}
