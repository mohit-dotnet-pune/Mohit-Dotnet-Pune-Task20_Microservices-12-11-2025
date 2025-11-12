using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderService.Clients;
using OrderService.Models;

namespace OrderService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private static readonly List<Order> _orders = new();
        private static int _nextId = 1;
        private readonly IProductApiClient _productApiClient;
        private readonly ILogger<OrdersController> _logger;

        public OrdersController(IProductApiClient productApiClient, ILogger<OrdersController> logger)
        {
            _productApiClient = productApiClient;
            _logger = logger;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Order>> GetOrders()
        {
            return Ok(_orders);
        }

        [HttpPost]
        public async Task<ActionResult<Order>> CreateOrder([FromBody] CreateOrderRequest request)
        {
            try
            {
                _logger.LogInformation("Creating new order for product ID: {ProductId}, Quantity: {Quantity}",
                    request.ProductId, request.Quantity);

                var product = await _productApiClient.GetProductByIdAsync(request.ProductId);

                Console.WriteLine(product);

                if (product == null)
                {
                    _logger.LogWarning("Product with ID: {ProductId} not found", request.ProductId);
                    return NotFound($"Product with ID {request.ProductId} not found");
                }

                var totalPrice = request.Quantity * product.Price;

                var order = new Order
                {
                    Id = _nextId++,
                    ProductId = request.ProductId,
                    Quantity = request.Quantity,
                    TotalPrice = totalPrice,
                    ProductName = product.Name
                };

                _orders.Add(order);

                _logger.LogInformation("Order created successfully. Order ID: {OrderId}, Total Price: {TotalPrice}",
                    order.Id, order.TotalPrice);

                return CreatedAtAction(nameof(GetOrders), order);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating order for product ID: {ProductId}",
                    request.ProductId);
                return StatusCode(500, "An error occurred while creating the order");
            }
        }
    }

    public class CreateOrderRequest
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
