using API.Repositories;
using Metiers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly IRepository<Categorie> _categorieRepository;

        public CategoriesController(IRepository<Categorie> categorieRepository)
        {
            _categorieRepository = categorieRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Categorie>>> GetCategories()
        {
            var categories = await _categorieRepository.FindAsync(c => c.EstActive);
            return Ok(categories);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Categorie>> GetCategorie(int id)
        {
            var categorie = await _categorieRepository.GetByIdAsync(id);
            if (categorie == null || !categorie.EstActive)
                return NotFound();

            return Ok(categorie);
        }

        [HttpPost]
       [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Categorie>> CreateCategorie(Categorie categorie)
        {
            // Clear validation errors for navigation properties
            ModelState.Remove("Articles");

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdCategorie = await _categorieRepository.AddAsync(categorie);
            return CreatedAtAction(nameof(GetCategorie), new { id = createdCategorie.Id }, createdCategorie);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateCategorie(int id, Categorie categorie)
        {
            if (id != categorie.Id)
                return BadRequest();

            await _categorieRepository.UpdateAsync(categorie);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteCategorie(int id)
        {
            var categorie = await _categorieRepository.GetByIdAsync(id);
            if (categorie == null)
                return NotFound();

            // Soft delete
            categorie.EstActive = false;
            await _categorieRepository.UpdateAsync(categorie);
            return NoContent();
        }
    }
}