using chillersWebsite.DAL;
using chillersWebsite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace chillersWebsite.Controllers
{
    [ApiController]
    [AllowAnonymous]
    [Route("api/mobile")]
    public class MobileApiController : Controller
    {
        private readonly ChillerDbContext _context;
        private readonly IPasswordHasher<Chillers> _chillerHasher;

        public MobileApiController(ChillerDbContext context, IPasswordHasher<Chillers> chillerHasher)
        {
            _context = context;
            _chillerHasher = chillerHasher;
        }

        // GET: /api/mobile/streams
        [HttpGet("streams")]
        public async Task<IActionResult> GetStreams()
        {
            var streams = await _context.tblStreams
                .OrderByDescending(s => s.StreamNum)
                .ToListAsync();

            return Ok(streams);
        }

        // GET: /api/mobile/stores
        [HttpGet("stores")]
        public async Task<IActionResult> GetStores()
        {
            var stores = await _context.tblStore.ToListAsync();
            return Ok(stores);
        }

        // GET: /api/mobile/products or /api/mobile/products?storeId=1
        [HttpGet("products")]
        public async Task<IActionResult> GetProducts([FromQuery] int? storeId)
        {
            var query = _context.tblProducts.AsQueryable();

            if (storeId.HasValue)
            {
                query = query.Where(p => p.StoreNum == storeId.Value);
            }

            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var products = await query.Select(p => new
            {
                p.ProductNum,
                p.StoreNum,
                p.Name,
                p.Price,
                // Convert relative /images/... path to full URL for Android Glide/Picasso
                ImageUrl = string.IsNullOrEmpty(p.ImageUrl)
                    ? null
                    : $"{baseUrl}{p.ImageUrl}"
            }).ToListAsync();

            return Ok(products);
        }

        // POST: /api/mobile/auth/register
        [HttpPost("auth/register")]
        public async Task<IActionResult> Register([FromBody] AuthRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
                    return BadRequest(new { message = "Email and password are required." });

                bool exists = await _context.tblChillers.AnyAsync(c => c.Email == request.Email);
                if (exists)
                    return Conflict(new { message = "An account with this email already exists." });

                var chiller = new Chillers
                {
                    Email = request.Email,
                    Firstname = string.IsNullOrWhiteSpace(request.Firstname) ? "User" : request.Firstname,
                    Lastname = string.IsNullOrWhiteSpace(request.Lastname) ? "" : request.Lastname
                };
                chiller.Password = _chillerHasher.HashPassword(chiller, request.Password);

                _context.tblChillers.Add(chiller);
                await _context.SaveChangesAsync();

                return Ok(new { chiller.ChillerNum, chiller.Email, message = "Account created successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message, inner = ex.InnerException?.Message });
            }
        }

        // POST: /api/mobile/auth/login
        [HttpPost("auth/login")]
        public async Task<IActionResult> Login([FromBody] AuthRequest request)
        {
            var chiller = await _context.tblChillers
                .FirstOrDefaultAsync(c => c.Email == request.Email);

            if (chiller == null)
                return Unauthorized(new { message = "Invalid email or password." });

            var result = _chillerHasher.VerifyHashedPassword(chiller, chiller.Password, request.Password);
            if (result == PasswordVerificationResult.Failed)
            {
                // Optional fallback if any legacy plain-text rows exist
                if (chiller.Password != request.Password)
                    return Unauthorized(new { message = "Invalid email or password." });
            }

            return Ok(new { chiller.ChillerNum, chiller.Email });
        }

        // POST: /api/mobile/orders
        [HttpPost("orders")]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
        {
            if (request.Items == null || !request.Items.Any())
                return BadRequest(new { message = "Order must contain at least one item." });

            var order = new Order
            {
                ChillerNum = request.ChillerNum,
                Status = "Pending",
                TotalAmount = 0m
            };

            _context.tblOrders.Add(order);
            await _context.SaveChangesAsync();

            decimal total = 0m;

            foreach (var line in request.Items)
            {
                var product = await _context.tblProducts.FindAsync(line.ProductNum);
                if (product == null) continue;

                var item = new Item
                {
                    OrderNum = order.OrderNum,
                    ProductNum = product.ProductNum,
                    Quantity = line.Quantity,
                    PriceAtPurchase = product.Price
                };

                _context.tbltems.Add(item);
                total += product.Price * line.Quantity;
            }

            order.TotalAmount = total;
            await _context.SaveChangesAsync();

            return Ok(new { order.OrderNum, order.TotalAmount, order.Status });
        }

        // POST: /api/mobile/investors/apply
        [HttpPost("investors/apply")]
        public async Task<IActionResult> ApplyAsInvestor([FromBody] Investor investor)
        {
            if (string.IsNullOrWhiteSpace(investor.Email))
                return BadRequest(new { message = "Email is required." });

            _context.tblInvestors.Add(investor);
            await _context.SaveChangesAsync();

            return Ok(new { investor.InvestNum, message = "Investor application submitted successfully." });
        }
    }

    public class AuthRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? Firstname { get; set; }
        public string? Lastname { get; set; }
    }

    public class CreateOrderRequest
    {
        public int ChillerNum { get; set; }
        public List<OrderItemDto> Items { get; set; } = new();
    }

    public class OrderItemDto
    {
        public int ProductNum { get; set; }
        public int Quantity { get; set; }
    }
}

