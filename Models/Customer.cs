namespace LINQ.Models
{
    public class Customer
    {
        public string CustomerID { get; set; }
        public Order[] Orders { get; set; }
    }
}
