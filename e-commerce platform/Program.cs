namespace e_commerce_platform
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter user type (Regular, Premium, Guest): ");
            string type = Console.ReadLine().ToLower();

            User user;
            if (type == "regular" || type == "r")
                user = new RegularUser();
            else if (type == "premium" || type == "p")
                user = new PremiumUser();
            else
                user = new GuestUser();

            Console.Write("Enter price: ");
            decimal price = decimal.Parse(Console.ReadLine());
            Console.Write("Enter quantity: ");
            int quantity = int.Parse(Console.ReadLine());

            Discount discount = user.GetDiscount();
            decimal discountAmount = discount != null ? discount.CalculateDiscount(price, quantity) : 0;
            decimal finalPrice = (price * quantity) - discountAmount;

            Console.WriteLine($"Discount: {discountAmount}");
            Console.WriteLine($"Final Price: {finalPrice}");
        }
    }
}
