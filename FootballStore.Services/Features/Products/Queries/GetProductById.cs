// Реалізує CQRS-запит для отримання одного продукту за Id та його обробник, який через сервіс повертає відповідний ProductDto або null
using MediatR;
using FootballStore.Services.DTOs;

namespace FootballStore.Services.Features.Products.Queries
{
    // Query для отримання одного продукту
    public record GetProductByIdQuery : IRequest<ProductDto?>
    {
        public int Id { get; init; }
    }

    // QueryHandler
    public class GetProductByIdQueryHandler 
        : IRequestHandler<GetProductByIdQuery, ProductDto?>
    {
        private readonly IProductService _productService;

        public GetProductByIdQueryHandler(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<ProductDto?> Handle(
            GetProductByIdQuery request,
            CancellationToken cancellationToken)
        {
            return await _productService.GetProductByIdAsync(
                request.Id, cancellationToken);
        }
    }
}
