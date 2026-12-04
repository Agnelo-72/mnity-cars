using Microsoft.AspNetCore.Mvc;
using MnityCars.Api.Repositories;
using MnityCars.Shared.Dtos;

namespace MnityCars.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaRepository categoriaRepository;

    public CategoriasController(ICategoriaRepository categoriaRepository)
    {
        this.categoriaRepository = categoriaRepository;
    }

    // GET api/categorias                  categorias principais
    // GET api/categorias?categoriaPaiId=1 subcategorias da categoria 1
    // (público)
    [HttpGet]
    public async Task<IActionResult> GetCategorias(int? categoriaPaiId = null)
    {
        var categorias = await categoriaRepository.ObterCategoriasAsync(categoriaPaiId);

        var resultado = categorias.Select(c => new CategoriaDto
        {
            CategoriaId = c.CategoriaId,
            CategoriaNome = c.CategoriaNome,
            CategoriaDescricao = c.CategoriaDescricao,
            CategoriaImagemURL = c.CategoriaImagemURL,
            CategoriaPaiId = c.CategoriaPaiId
        });

        return Ok(resultado);
    }
}
