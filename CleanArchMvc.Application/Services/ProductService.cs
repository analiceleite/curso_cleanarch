using AutoMapper;
using CleanArchMvc.Application.DTOs;
using CleanArchMvc.Application.Interfaces;
using CleanArchMvc.Application.Products.Commands;
using CleanArchMvc.Application.Products.Queries;
using MediatR;

namespace CleanArchMvc.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        public ProductService(IMediator mediator, IMapper mapper)
        {
            _mediator = mediator;
            _mapper = mapper;
        }

        public async Task<ProductDTO> GetByIdAsync(int? id)
        {
            var query = new GetProductByIdQuery(id.Value);
            return await _mediator.Send(query);
        }

        public async Task<ProductDTO> GetProductCategoryAsync(int? id)
        {
            var query = new GetProductByIdQuery(id.Value);
            return await _mediator.Send(query);
        }

        public async Task<IEnumerable<ProductDTO>> GetProductsAsync()
        {
            var query = new GetProductsQuery();
            return await _mediator.Send(query);
        }

        public async Task AddAsync(ProductDTO productDTO)
        {
            var command = _mapper.Map<ProductCreateCommand>(productDTO);
            await _mediator.Send(command);
        }

        public async Task RemoveAsync(int? id)
        {
            var command = new ProductRemoveCommand(id.Value);
            await _mediator.Send(command);
        }

        public async Task UpdateAsync(ProductDTO productDTO)
        {
            var command = _mapper.Map<ProductUpdateCommand>(productDTO);
            await _mediator.Send(command);
        }
    }
}
