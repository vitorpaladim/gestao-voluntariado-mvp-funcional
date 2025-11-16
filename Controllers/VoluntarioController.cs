using GestaoVoluntariado.Data;
using GestaoVoluntariado.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace GestaoVoluntariado.Controllers
{
    [Authorize] // Apenas usuários autenticados podem acessar
    public class VoluntarioController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Usuario> _userManager;

        public VoluntarioController(ApplicationDbContext context, UserManager<Usuario> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private async Task<Usuario> GetCurrentUserAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || user.IsONG)
            {
                // Redireciona para a Home ou uma página de erro se não for um Voluntário
                return null;
            }
            return user;
        }

        // GET: Voluntario/BuscarProgramas
        public async Task<IActionResult> BuscarProgramas()
        {
            var user = await GetCurrentUserAsync();
            if (user == null) return RedirectToAction("Index", "Home");

            var programas = await _context.ProgramasVoluntariado
                .Include(p => p.ONG)
                .ToListAsync();

            return View(programas);
        }

        // GET: Voluntario/DetalhesPrograma/5
        public async Task<IActionResult> DetalhesPrograma(int? id)
        {
            var user = await GetCurrentUserAsync();
            if (user == null) return RedirectToAction("Index", "Home");

            if (id == null) return NotFound();

            var programa = await _context.ProgramasVoluntariado
                .Include(p => p.ONG)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (programa == null) return NotFound();

            // Verifica se o voluntário já se inscreveu
            ViewBag.JaInscrito = await _context.Inscricoes
                .AnyAsync(i => i.ProgramaId == id && i.UsuarioId == user.Id);

            return View(programa);
        }

        // POST: Voluntario/Inscrever/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Inscrever(int programaId)
        {
            var user = await GetCurrentUserAsync();
            if (user == null) return RedirectToAction("Index", "Home");

            var programa = await _context.ProgramasVoluntariado.FindAsync(programaId);
            if (programa == null) return NotFound();

            // Verifica se já está inscrito
            var jaInscrito = await _context.Inscricoes
                .AnyAsync(i => i.ProgramaId == programaId && i.UsuarioId == user.Id);

            if (jaInscrito)
            {
                TempData["MensagemErro"] = "Você já está inscrito neste programa.";
                return RedirectToAction(nameof(DetalhesPrograma), new { id = programaId });
            }

            var inscricao = new Inscricao
            {
                ProgramaId = programaId,
                UsuarioId = user.Id,
                DataInscricao = System.DateTime.Now,
                Status = StatusInscricao.Pendente // Status inicial
            };

            _context.Inscricoes.Add(inscricao);
            await _context.SaveChangesAsync();

            TempData["MensagemSucesso"] = "Inscrição realizada com sucesso! Aguarde a aprovação da ONG.";
            return RedirectToAction(nameof(MinhasInscricoes));
        }

        // GET: Voluntario/MinhasInscricoes
        public async Task<IActionResult> MinhasInscricoes()
        {
            var user = await GetCurrentUserAsync();
            if (user == null) return RedirectToAction("Index", "Home");

            var inscricoes = await _context.Inscricoes
                .Include(i => i.Programa)
                .Include(i => i.Programa.ONG)
                .Where(i => i.UsuarioId == user.Id)
                .OrderByDescending(i => i.DataInscricao)
                .ToListAsync();

            return View(inscricoes);
        }

        // GET: Voluntario/Perfil
        public async Task<IActionResult> Perfil()
        {
            var user = await GetCurrentUserAsync();
            if (user == null) return RedirectToAction("Index", "Home");

            return View(user);
        }

        // POST: Voluntario/EditarPerfil
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarPerfil(Usuario model)
        {
            var user = await GetCurrentUserAsync();
            if (user == null) return RedirectToAction("Index", "Home");

            if (ModelState.IsValid)
            {
                user.NomeCompleto = model.NomeCompleto;
                user.Telefone = model.Telefone;
                // Outros campos do perfil podem ser adicionados aqui

                var result = await _userManager.UpdateAsync(user);

                if (result.Succeeded)
                {
                    TempData["MensagemSucesso"] = "Perfil atualizado com sucesso!";
                    return RedirectToAction(nameof(Perfil));
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            return View(model);
        }
    }
}
