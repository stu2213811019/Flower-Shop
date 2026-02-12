namespace FlowerShop.Models.Requests
{
    public class SellFlowerRequest
    {
        public Guid FlowerId { get; set; }

        public Guid CustomerId { get; set; }

        public int Quantity { get; set; }
    }
}
