// CommandesController.cs
// No changes needed (uses DTOs for POST, not entities)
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
    public class CommandesController : ControllerBase
    {
        private readonly ICommandeService _commandeService;

        public CommandesController(ICommandeService commandeService)
        {
            _commandeService = commandeService;
        }

        [HttpGet("mes-commandes")]
        public async Task<ActionResult<IEnumerable<Commande>>> GetMesCommandes()
        {
            var utilisateurId = GetCurrentUserId();
            var commandes = await _commandeService.GetCommandesByUtilisateurAsync(utilisateurId);
            return Ok(commandes);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Commande>> GetCommande(int id)
        {
            var utilisateurId = GetCurrentUserId();
            var commande = await _commandeService.GetCommandeDetailleeAsync(id, utilisateurId);

            if (commande == null)
                return NotFound();

            return Ok(commande);
        }

        [HttpPost]
        public async Task<ActionResult<Commande>> CreerCommande([FromBody] CreerCommandeRequest request)
        {
            try
            {
                var utilisateurId = GetCurrentUserId();
                var commande = await _commandeService.CreerCommandeAsync(
                    utilisateurId,
                    request.AdresseLivraison,
                    request.MethodePaiement);

                return CreatedAtAction(nameof(GetCommande), new { id = commande.Id }, commande);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("{id}/confirmer-paiement")]
        public async Task<IActionResult> ConfirmerPaiement(int id)
        {
            try
            {
                var utilisateurId = GetCurrentUserId();
                var result = await _commandeService.ConfirmerPaiementAsync(id, utilisateurId);

                if (!result)
                    return NotFound();

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("{id}/annuler")]
        public async Task<IActionResult> AnnulerCommande(int id)
        {
            try
            {
                var utilisateurId = GetCurrentUserId();
                var result = await _commandeService.AnnulerCommandeAsync(id, utilisateurId);

                if (!result)
                    return NotFound();

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}/statut")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ChangerStatut(int id, [FromBody] ChangerStatutRequest request)
        {
            try
            {
                var result = await _commandeService.ChangerStatutCommandeAsync(id, request.Statut);

                if (!result)
                    return BadRequest(new { message = "Transition de statut non autorisée" });

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("admin/statistiques")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<object>> GetStatistiques()
        {
            var chiffreAffaires = await _commandeService.CalculerChiffreAffairesAsync();
            var commandesRecentes = await _commandeService.GetCommandesRecentesAsync(5);
            var statistiques = await _commandeService.GetStatistiquesCommandesAsync();
            var commandesDuJour = await _commandeService.GetNombreCommandesDuJourAsync();

            return Ok(new
            {
                ChiffreAffaires = chiffreAffaires,
                CommandesDuJour = commandesDuJour,
                Statistiques = statistiques,
                CommandesRecentes = commandesRecentes
            });
        }

        [HttpGet("admin/recentes")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<Commande>>> GetCommandesRecentes()
        {
            var commandes = await _commandeService.GetCommandesRecentesAsync();
            return Ok(commandes);
        }

        [HttpGet("admin/par-statut/{statut}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<Commande>>> GetCommandesParStatut(string statut)
        {
            var commandes = await _commandeService.GetCommandesParStatutAsync(statut);
            return Ok(commandes);
        }

        private int GetCurrentUserId()
        {
            return int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value);
        }
    }

    public class CreerCommandeRequest
    {
        public string AdresseLivraison { get; set; }
        public string MethodePaiement { get; set; }
    }

    public class ChangerStatutRequest
    {
        public string Statut { get; set; }
    }
}