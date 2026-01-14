// Реалізує CQRS-команду для оновлення продукту та її обробник, який через сервіс змінює дані продукту за Id і повертає оновлений DTO
using MediatR;
using FootballStore.Services.DTOs;

namespace FootballStore.Services.Features.Products.Commands
{
    public record UpdateProductCommand : IRequest<ProductDto?>
    {
        public int Id { get; init; }
        public required ProductUpdateDto Dto { get; init; }
    }

    public class UpdateProductCommandHandler
        : IRequestHandler<UpdateProductCommand, ProductDto?>
    {
        private readonly IProductService _productService;

        public UpdateProductCommandHandler(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<ProductDto?> Handle(
            UpdateProductCommand request,
            CancellationToken cancellationToken)
        {
            return await _productService.UpdateProductAsync(
                request.Id, request.Dto, cancellationToken);
        }
    }
}
