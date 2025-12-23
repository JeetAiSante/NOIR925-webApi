using NOIR925.Application.DTOs;
using NOIR925.Application.Interfaces;
using NOIR925.Application.Services.IServices;
using NOIR925.Domain.Entities;
using NOIR925.Infrastructure.Repositories;

namespace NOIR925.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IProductRepository _productRepository;

        public OrderService(IOrderRepository orderRepository, IProductRepository productRepository)
        {
            _orderRepository = orderRepository;
            _productRepository = productRepository;
        }

        public async Task<ApiResponse<OrderDto>> GetByIdAsync(int id)
        {
            var order = await _orderRepository.GetByIdAsync(id);
            if (order == null)
                return ApiResponse<OrderDto>.ErrorResponse("Order not found");

            return ApiResponse<OrderDto>.SuccessResponse(MapToDto(order));
        }

        public async Task<ApiResponse<List<OrderDto>>> GetByUserIdAsync(int userId)
        {
            var orders = await _orderRepository.GetByUserIdAsync(userId);
            var dtos = orders.Select(MapToDto).ToList();
            return ApiResponse<List<OrderDto>>.SuccessResponse(dtos);
        }

        public async Task<ApiResponse<PaginatedResult<OrderDto>>> GetPaginatedAsync(int pageNumber, int pageSize, int? userId = null, string? status = null)
        {
            var result = await _orderRepository.GetPaginatedAsync(pageNumber, pageSize, userId, status);

            var paginatedDto = new PaginatedResult<OrderDto>
            {
                Items = result.Items.Select(MapToDto).ToList(),
                TotalCount = result.TotalCount,
                PageNumber = result.PageNumber,
                PageSize = result.PageSize
            };

            return ApiResponse<PaginatedResult<OrderDto>>.SuccessResponse(paginatedDto);
        }

        public async Task<ApiResponse<OrderDto>> CreateAsync(CreateOrderDto dto)
        {
            try
            {
                // Validate products and calculate total
                decimal totalAmount = 0;
                var orderItems = new List<OrderItem>();

                foreach (var item in dto.OrderItems)
                {
                    var product = await _productRepository.GetByIdAsync(item.ProductId);
                    if (product == null)
                        return ApiResponse<OrderDto>.ErrorResponse($"Product {item.ProductId} not found");

                    if (product.Stock < item.Quantity)
                        return ApiResponse<OrderDto>.ErrorResponse($"Insufficient stock for {product.Name}");

                    var price = product.SalePrice ?? product.BasePrice;

                    if (item.VariantId.HasValue)
                    {
                        var variant = product.Variants.FirstOrDefault(v => v.VariantId == item.VariantId.Value);
                        if (variant != null)
                            price += variant.AdditionalPrice;
                    }

                    orderItems.Add(new OrderItem
                    {
                        ProductId = item.ProductId,
                        VariantId = item.VariantId,
                        Quantity = item.Quantity,
                        Price = price
                    });

                    totalAmount += price * item.Quantity;
                }

                var order = new Order
                {
                    UserId = dto.UserId,
                    TotalAmount = totalAmount,
                    PaymentMode = dto.PaymentMode,
                    Status = "Pending",
                    OrderItems = orderItems
                };

                var created = await _orderRepository.AddAsync(order);

                // Update stock
                foreach (var item in dto.OrderItems)
                {
                    var product = await _productRepository.GetByIdAsync(item.ProductId);
                    if (product != null)
                    {
                        product.Stock -= item.Quantity;
                        await _productRepository.UpdateAsync(product);
                    }
                }

                return ApiResponse<OrderDto>.SuccessResponse(MapToDto(created), "Order created successfully");
            }
            catch (Exception ex)
            {
                return ApiResponse<OrderDto>.ErrorResponse($"Error creating order: {ex.Message}");
            }
        }

        public async Task<ApiResponse<bool>> UpdateStatusAsync(int orderId, string status)
        {
            var updated = await _orderRepository.UpdateStatusAsync(orderId, status);
            if (!updated)
                return ApiResponse<bool>.ErrorResponse("Order not found");

            return ApiResponse<bool>.SuccessResponse(true, "Order status updated successfully");
        }

        private static OrderDto MapToDto(Order order)
        {
            return new OrderDto
            {
                OrderId = order.OrderId,
                UserId = order.UserId,
                Username = order.User?.Username,
                TotalAmount = order.TotalAmount,
                PaymentMode = order.PaymentMode,
                Status = order.Status,
                CreatedAt = order.CreatedAt,
                OrderItems = order.OrderItems.Select(oi => new OrderItemDto
                {
                    OrderItemId = oi.OrderItemId,
                    ProductId = oi.ProductId,
                    ProductName = oi.Product?.Name ?? string.Empty,
                    ProductImage = oi.Product?.Images.FirstOrDefault(i => i.IsPrimary)?.ImageUrl,
                    VariantId = oi.VariantId,
                    VariantName = oi.Variant?.Name,
                    Quantity = oi.Quantity,
                    Price = oi.Price,
                    TotalPrice = oi.Quantity * oi.Price
                }).ToList()
            };
        }
    }

}
