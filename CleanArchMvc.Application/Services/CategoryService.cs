using AutoMapper;
using CleanArchMvc.Application.Categories.Commands;
using CleanArchMvc.Application.Categories.Queries;
using CleanArchMvc.Application.DTOs;
using CleanArchMvc.Application.Interfaces;
using MediatR;

namespace CleanArchMvc.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        public CategoryService(IMediator mediator, IMapper mapper)
        {
            _mediator = mediator;
            _mapper = mapper;
        }

        public async Task<CategoryDTO> GetByIdAsync(int? id)
        {
            var query = new GetCategoryByIdQuery(id.Value);
            return await _mediator.Send(query);
        }

        public async Task<IEnumerable<CategoryDTO>> GetCategoriesAsync()
        {
            var query = new GetCategoriesQuery();
            return await _mediator.Send(query);
        }

        public async Task AddAsync(CategoryDTO categoryDTO)
        {
            var command = _mapper.Map<CategoryCreateCommand>(categoryDTO);
            await _mediator.Send(command);
        }

        public async Task RemoveAsync(int? id)
        {
            var command = new CategoryRemoveCommand(id.Value);
            await _mediator.Send(command);
        }

        public async Task UpdateAsync(CategoryDTO categoryDTO)
        {
            var command = _mapper.Map<CategoryUpdateCommand>(categoryDTO);
            await _mediator.Send(command);
        }
    }
}
