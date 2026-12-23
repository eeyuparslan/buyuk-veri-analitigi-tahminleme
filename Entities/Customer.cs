
namespace SatisPazarlama_Tahmin.Entities
{
    public class Customer
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string CustomerSurname { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerPhone { get; set; }
        public string CustomerImageURL { get; set; }
        public string CustomerCountry { get; set; }
        public string CustomerCity { get; set; }
        public string CustomerDistrict { get; set; }
        public string CustomerAddress { get; set; }
        public string? CustomerDescription { get; set; }

        public List<Order> Orders { get; set; }
        public List<Review> Reviews { get; set; }
        
    }
}
