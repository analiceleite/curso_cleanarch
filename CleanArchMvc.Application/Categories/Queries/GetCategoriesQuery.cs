using CleanArchMvc.Application.DTOs;
using MediatR;

namespace CleanArchMvc.Application.Categories.Queries
{
    public class GetCategoriesQuery : IRequest<IEnumerable<CategoryDTO>> { }
}
