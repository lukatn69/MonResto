// ArticlesController.cs
// Minor change: Removed duplicated [HttpPost] attribute
using API.Data;
using API.Repositories;
using Metiers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArticlesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IRepository<Article> _articleRepository;

        public ArticlesController(ApplicationDbContext context, IRepository<Article> articleRepository)
        {
            _context = context;
            _articleRepository = articleRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Article>>> GetArticles()
        {
            var articles = await _context.Articles
                .Include(a => a.Categorie)
                .Where(a => a.EstDisponible)
                .ToListAsync();
            return Ok(articles);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Article>> GetArticle(int id)
        {
            var article = await _context.Articles
                .Include(a => a.Categorie)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (article == null)
                return NotFound();

            return Ok(article);
        }

        [HttpPost]
        public async Task<ActionResult<Article>> CreateArticle(Article article)
        {
            // Clear validation errors for navigation properties
            ModelState.Remove("Categorie");
            ModelState.Remove("ItemPaniers");
            ModelState.Remove("ItemCommandes");

            // Re-validate ModelState after removing navigation property errors
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdArticle = await _articleRepository.AddAsync(article);
            return CreatedAtAction(nameof(GetArticle), new { id = createdArticle.Id }, createdArticle);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateArticle(int id, Article article)
        {
            if (id != article.Id)
                return BadRequest();

            await _articleRepository.UpdateAsync(article);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteArticle(int id)
        {
            var result = await _articleRepository.DeleteAsync(id);
            if (!result)
                return NotFound();

            return NoContent();
        }

        [HttpGet("categorie/{categorieId}")]
        public async Task<ActionResult<IEnumerable<Article>>> GetArticlesByCategorie(int categorieId)
        {
            var articles = await _context.Articles
                .Include(a => a.Categorie)
                .Where(a => a.CategorieId == categorieId && a.EstDisponible)
                .ToListAsync();
            return Ok(articles);
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Article>>> SearchArticles([FromQuery] string searchTerm)
        {
            var articles = await _context.Articles
                .Include(a => a.Categorie)
                .Where(a => a.EstDisponible &&
                           (a.Nom.Contains(searchTerm) || a.Description.Contains(searchTerm)))
                .ToListAsync();
            return Ok(articles);
        }
    }
}