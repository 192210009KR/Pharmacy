using Microsoft.EntityFrameworkCore;
using Pharmacy.AppDbContext;
using Pharmacy.DTOs;
using Pharmacy.Models;

namespace Pharmacy.Services
{
    public class CartService
    {
        private readonly ApplicationDbContext _context;

        public CartService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> AddToCartAsync(AddToCartDto dto)
        {
            var medicine = await _context.Medicines.FindAsync(dto.MedicineId);

            if (medicine == null)
                return "Medicine not found";

            if (dto.Quantity > medicine.Stock)
                return "Not enough stock";

            var existing = await _context.CartItems
                .FirstOrDefaultAsync(c => c.UserId == dto.UserId && c.MedicineId == dto.MedicineId);

            if (existing != null)
            {
                existing.Quantity += dto.Quantity;
            }
            else
            {
                await _context.CartItems.AddAsync(new CartItem
                {
                    UserId = dto.UserId,
                    MedicineId = dto.MedicineId,
                    Quantity = dto.Quantity
                });
            }

            await _context.SaveChangesAsync();
            return "Added to cart";
        }

        public async Task<List<CartItem>> GetCartAsync(int userId)
        {
            return await _context.CartItems
                .Include(c => c.Medicine)
                .Where(c => c.UserId == userId)
                .ToListAsync();
        }

        public async Task<string> RemoveCartItemAsync(int id)
        {
            var item = await _context.CartItems.FindAsync(id);

            if (item == null)
                return "Item not found";

            _context.CartItems.Remove(item);
            await _context.SaveChangesAsync();

            return "Removed";
        }
    }
}