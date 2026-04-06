namespace Pharmacy.DTOs
{
    public class AddToCartDto
    {
        public int UserId { get; set; }
        public int MedicineId { get; set; }
        public int Quantity { get; set; }
    }
}