namespace EduHub.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string StudentId { get; set; } 
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string PaymentStatus { get; set; } 
        public string StripeSessionId { get; set; }

        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}