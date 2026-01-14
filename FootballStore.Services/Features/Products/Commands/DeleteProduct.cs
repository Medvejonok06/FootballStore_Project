// Реалізує CQRS-команду для видалення продукту та її обробник, який через сервіс виконує видалення за Id і повертає результат
using MediatR;

namespace FootballStore.Services.Features.Products.Commands
{
    public record DeleteProductCommand : IRequest<bool>
    {
        public int Id { get; init; }
    }

    public class DeleteProductCommandHandler
        : IRequestHandler<DeleteProductCommand, bool>
    {
        private readonly IProductService _productService;

        public DeleteProductCommandHandler(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<bool> Handle(
            DeleteProductCommand request,
            CancellationToken cancellationToken)
        {
            return await _productService.DeleteProductAsync(
                request.Id, cancellationToken);
        }
    }
}
