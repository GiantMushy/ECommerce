using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Orders.API.Data;
using Orders.API.Models;
using Orders.API.Models.Entities;

namespace Orders.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly OrdersDbContext _context;

        public OrdersController(OrdersDbContext context)
        {
            _context = context;
        }

        // POST: api/orders
        [HttpPost]
        public async Task<ActionResult<OrderDTO>> CreateOrder(CreateOrderDTO createDto)
        {
            var order = new Order
            {
                EmailAddress = createDto.EmailAddress,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                ShippingAddress = new ShippingAddress
                {
                    Street = createDto.ShippingAddress.Street,
                    City = createDto.ShippingAddress.City,
                    State = createDto.ShippingAddress.State,
                    ZipCode = createDto.ShippingAddress.ZipCode,
                    Country = createDto.ShippingAddress.Country
                }
            };

            // Add order items and calculate total
            decimal totalAmount = 0;
            foreach (var item in createDto.Items)
            {
                // In a real app, you'd fetch product details from Catalog API
                var orderItem = new OrderItem
                {
                    ProductId = item.ProductId,
                    ProductName = $"Product {item.ProductId}", // Placeholder
                    Quantity = item.Quantity,
                    UnitPrice = 10.00m // Placeholder price
                };
                
                totalAmount += orderItem.Quantity * orderItem.UnitPrice;
                order.Items.Add(orderItem);
            }

            order.TotalAmount = totalAmount;

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            var dto = new OrderDTO
            {
                Id = order.Id,
                EmailAddress = order.EmailAddress,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                CreatedAt = order.CreatedAt
            };

            return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, dto);
        }

        // GET: api/orders/5
        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDetailDTO>> GetOrder(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Items)
                .Include(o => o.ShippingAddress)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            var dto = new OrderDetailDTO
            {
                Id = order.Id,
                EmailAddress = order.EmailAddress,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                CreatedAt = order.CreatedAt,
                UpdatedAt = order.UpdatedAt,
                Items = order.Items.Select(i => new OrderItemDTO
                {
                    ProductId = i.ProductId,
                    ProductName = i.ProductName,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                }).ToList(),
                ShippingAddress = new ShippingAddressDTO
                {
                    Street = order.ShippingAddress.Street,
                    City = order.ShippingAddress.City,
                    State = order.ShippingAddress.State,
                    ZipCode = order.ShippingAddress.ZipCode,
                    Country = order.ShippingAddress.Country
                }
            };

            return Ok(dto);
        }

        // GET: api/orders
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderDTO>>> GetOrders()
        {
            var orders = await _context.Orders
                .Select(o => new OrderDTO
                {
                    Id = o.Id,
                    EmailAddress = o.EmailAddress,
                    TotalAmount = o.TotalAmount,
                    Status = o.Status,
                    CreatedAt = o.CreatedAt
                })
                .ToListAsync();

            return Ok(orders);
        }

        // GET: api/orders/users/{email}
        [HttpGet("users/{email}")]
        public async Task<ActionResult<IEnumerable<UserDTO>>> GetUserOrders(string email)
        {
            var orders = await _context.Orders
                .Where(o => o.EmailAddress == email)
                .Select(o => new UserDTO
                {
                    Id = o.Id,
                    TotalAmount = o.TotalAmount,
                    Status = o.Status,
                    CreatedAt = o.CreatedAt
                })
                .ToListAsync();

            return Ok(orders);
        }
    }

    // Input DTOs
    public class CreateOrderDTO
    {
        public string EmailAddress { get; set; } = string.Empty;
        public List<CreateOrderItemDTO> Items { get; set; } = new();
        public CreateShippingAddressDTO ShippingAddress { get; set; } = new();
    }

    public class CreateOrderItemDTO
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }

    public class CreateShippingAddressDTO
    {
        public string Street { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string ZipCode { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
    }

    // Output DTOs
    public class OrderDetailDTO
    {
        public int Id { get; set; }
        public string EmailAddress { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public List<OrderItemDTO> Items { get; set; } = new();
        public ShippingAddressDTO ShippingAddress { get; set; } = new();
    }

    public class OrderItemDTO
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    public class ShippingAddressDTO
    {
        public string Street { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string ZipCode { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
    }
}
