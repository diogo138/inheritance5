namespace Order.Entities
{
    public class UsedProducts : Product
    {
        public DateTime ManufactureDate { get; set; } 

        public UsedProducts()
        {
        }

        public UsedProducts(string name, double price, DateTime manufactureDate) 
        : base( name, price)
        {
            ManufactureDate = manufactureDate;
        }

        public override string PriceTag()
        {
            return " (used) " + base.PriceTag() + $"(Manufacture date: {ManufactureDate})";
        }
    }
}