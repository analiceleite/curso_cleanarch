using System.Threading.Tasks;
using CleanArchMvc.Application.Categories.Queries;
using CleanArchMvc.Application.DTOs;
using CleanArchMvc.Application.Products.Commands;
using CleanArchMvc.Application.Products.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CleanArchMvc.WebUI.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IMediator _mediator;

        public ProductsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var products = await _mediator.Send(new GetProductsQuery());
            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.CategoryId = await GetCategoriesSelectList();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(ProductDTO productDto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.CategoryId = await GetCategoriesSelectList();
                return View(productDto);
            }

            var command = new ProductCreateCommand
            {
                Name = productDto.Name,
                Description = productDto.Description,
                Price = productDto.Price,
                Stock = productDto.Stock,
                Image = productDto.Image,
                CategoryId = productDto.CategoryId
            };
            await _mediator.Send(command);
            TempData["Success"] = "Produto criado com sucesso.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var productDto = await _mediator.Send(new GetProductByIdQuery(id.Value));

            if (productDto == null)
                return NotFound();

            ViewBag.CategoryId = await GetCategoriesSelectList(productDto.CategoryId);
            return View(productDto);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ProductDTO productDto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.CategoryId = await GetCategoriesSelectList(productDto.CategoryId);
                return View(productDto);
            }

            var command = new ProductUpdateCommand
            {
                Id = productDto.Id,
                Name = productDto.Name,
                Description = productDto.Description,
                Price = productDto.Price,
                Stock = productDto.Stock,
                Image = productDto.Image,
                CategoryId = productDto.CategoryId
            };
            await _mediator.Send(command);
            TempData["Success"] = "Produto atualizado com sucesso.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var productDto = await _mediator.Send(new GetProductByIdQuery(id.Value));

            if (productDto == null)
                return NotFound();

            return View(productDto);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var productDto = await _mediator.Send(new GetProductByIdQuery(id.Value));

            if (productDto == null)
                return NotFound();

            return View(productDto);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int? id)
        {
            if (id == null)
                return NotFound();

            await _mediator.Send(new ProductRemoveCommand(id.Value));
            TempData["Success"] = "Produto excluído com sucesso.";
            return RedirectToAction(nameof(Index));
        }

        private async Task<SelectList> GetCategoriesSelectList(int? selectedId = null)
        {
            var categories = await _mediator.Send(new GetCategoriesQuery());
            return new SelectList(categories, "Id", "Name", selectedId);
        }
    }
}
