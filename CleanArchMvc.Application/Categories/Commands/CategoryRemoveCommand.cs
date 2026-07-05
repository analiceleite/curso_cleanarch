using CleanArchMvc.Application.DTOs;
using MediatR;

namespace CleanArchMvc.Application.Categories.Commands
{
    public class CategoryRemoveCommand : IRequest<CategoryDTO>
    {
        public int Id { get; set; }

        public CategoryRemoveCommand(int id)
        {
            Id = id;
        }
    }
}
