namespace SatisPazarlama_Tahmin.Entities
{
    public class Order
    {
        public int OrderID { get; set; }
        public int ProductID { get; set; }
        public int CustomerID { get; set; }
        public int Quantity { get; set; }
        public string PaymentMethod { get; set; }
        public string OrderStatus { get; set; }
        public DateTime OrderDate { get; set; }
        public string OrderNotes { get; set; }

        public Product Product { get; set; }
        public Customer Customer { get; set; }
    }
}
