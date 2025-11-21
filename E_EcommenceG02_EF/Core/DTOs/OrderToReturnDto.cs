namespace E.EcommenceG02.Core.DTOs
{
    public class OrderToReturnDto
    {
        public int Id { get; set; }
        public string Customer { get; set; } = string.Empty;
        public decimal Total { get; set; }
    }
}
