using System;
using System.Threading.Tasks;
using CleanArchMvc.Application.Categories.Commands;
using CleanArchMvc.Application.Categories.Queries;
using CleanArchMvc.Application.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchMvc.WebUI.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly IMediator _mediator;

        public CategoriesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var categories = await _mediator.Send(new GetCategoriesQuery());
            return View(categories);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CategoryDTO categoryDto)
        {
            if (!ModelState.IsValid)
                return View(categoryDto);

            var command = new CategoryCreateCommand { Name = categoryDto.Name };
            await _mediator.Send(command);
            TempData["Success"] = "Categoria criada com sucesso.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var categoryDto = await _mediator.Send(new GetCategoryByIdQuery(id.Value));

            if (categoryDto == null)
                return NotFound();

            return View(categoryDto);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(CategoryDTO categoryDto)
        {
            if (!ModelState.IsValid)
                return View(categoryDto);

            var command = new CategoryUpdateCommand
            {
                Id = categoryDto.Id,
                Name = categoryDto.Name
            };
            await _mediator.Send(command);
            TempData["Success"] = "Categoria atualizada com sucesso.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var categoryDto = await _mediator.Send(new GetCategoryByIdQuery(id.Value));

            if (categoryDto == null)
                return NotFound();

            return View(categoryDto);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var categoryDto = await _mediator.Send(new GetCategoryByIdQuery(id.Value));

            if (categoryDto == null)
                return NotFound();

            return View(categoryDto);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int? id)
        {
            if (id == null)
                return NotFound();

            await _mediator.Send(new CategoryRemoveCommand(id.Value));
            TempData["Success"] = "Categoria excluída com sucesso.";
            return RedirectToAction(nameof(Index));
        }
    }
}
