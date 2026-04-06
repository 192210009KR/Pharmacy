using Microsoft.EntityFrameworkCore;
using Pharmacy.AppDbContext;
using Pharmacy.DTOs;
using Pharmacy.Models;

namespace Pharmacy.Services
{
    public class OrderService
    {
        private readonly ApplicationDbContext _context;

        public OrderService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> CreateOrderAsync(CreateOrderDto dto)
        {
            var cartItems = await _context.CartItems
                .Include(c => c.Medicine)
                .Where(c => c.UserId == dto.UserId)
                .ToListAsync();

            if (!cartItems.Any())
                return "Cart is empty";

            decimal total = 0;

            foreach (var item in cartItems)
            {
                total += item.Medicine!.Price * item.Quantity;
            }

            var order = new Order
            {
                UserId = dto.UserId,
                Status = "PendingApproval",
                TotalAmount = total
            };

            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();

            var orderItems = cartItems.Select(c => new OrderItem
            {
                OrderId = order.Id,
                MedicineId = c.MedicineId,
                Quantity = c.Quantity,
                UnitPrice = c.Medicine!.Price,
                SubTotal = c.Medicine.Price * c.Quantity
            });

            await _context.OrderItems.AddRangeAsync(orderItems);

            _context.CartItems.RemoveRange(cartItems);

            await _context.SaveChangesAsync();

            return "Order created";
        }

        public async Task<List<Order>> GetOrdersAsync(int userId)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(i => i.Medicine)
                .Where(o => o.UserId == userId)
                .ToListAsync();
        }
    }
}