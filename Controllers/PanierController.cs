// PanierController.cs
// No changes needed (uses DTOs for POST/PUT)
using API.Services;
using Metiers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PaniersController : ControllerBase
    {
        private readonly IPanierService _panierService;

        public PaniersController(IPanierService panierService)
        {
            _panierService = panierService;
        }

        [HttpGet]
        public async Task<ActionResult<Panier>> GetMonPanier()
        {
            var utilisateurId = GetCurrentUserId();
            var panier = await _panierService.GetPanierAvecItemsAsync(utilisateurId);
            return Ok(panier);
        }

        [HttpPost("ajouter")]
        public async Task<ActionResult<ItemPanier>> AjouterArticle([FromBody] AjouterArticleRequest request)
        {
            try
            {
                var utilisateurId = GetCurrentUserId();
                var item = await _panierService.AjouterArticleAuPanierAsync(utilisateurId, request.ArticleId, request.Quantite);
                return Ok(item);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("retirer/{itemPanierId}")]
        public async Task<IActionResult> RetirerArticle(int itemPanierId)
        {
            var utilisateurId = GetCurrentUserId();
            var result = await _panierService.RetirerArticleDuPanierAsync(utilisateurId, itemPanierId);

            if (!result)
                return NotFound();

            return NoContent();
        }

        [HttpPut("modifier-quantite")]
        public async Task<IActionResult> ModifierQuantite([FromBody] ModifierQuantiteRequest request)
        {
            var utilisateurId = GetCurrentUserId();
            var result = await _panierService.ModifierQuantiteAsync(utilisateurId, request.ItemPanierId, request.Quantite);

            if (!result)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("vider")]
        public async Task<IActionResult> ViderPanier()
        {
            var utilisateurId = GetCurrentUserId();
            var result = await _panierService.ViderPanierAsync(utilisateurId);

            if (!result)
                return NotFound();

            return NoContent();
        }

        [HttpGet("total")]
        public async Task<ActionResult<decimal>> GetTotalPanier()
        {
            var utilisateurId = GetCurrentUserId();
            var total = await _panierService.CalculerTotalPanierAsync(utilisateurId);
            return Ok(total);
        }

        private int GetCurrentUserId()
        {
            return int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value);
        }
    }

    public class AjouterArticleRequest
    {
        public int ArticleId { get; set; }
        public int Quantite { get; set; } = 1;
    }

    public class ModifierQuantiteRequest
    {
        public int ItemPanierId { get; set; }
        public int Quantite { get; set; }
    }
}
