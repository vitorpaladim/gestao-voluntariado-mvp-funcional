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
    public class ONGController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Usuario> _userManager;

        public ONGController(ApplicationDbContext context, UserManager<Usuario> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private async Task<ONG> GetCurrentONGAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null || !user.IsONG)
            {
                return null;
            }
            return await _context.ONGs.FirstOrDefaultAsync(o => o.UsuarioId == user.Id);
        }

        // GET: ONG/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var ong = await GetCurrentONGAsync();
            if (ong == null)
            {
                // Redireciona para o cadastro da ONG se o usuário for ONG mas a entidade não existir
                return RedirectToAction("RegisterONG", "Account");
            }

            var programas = await _context.ProgramasVoluntariado
                .Where(p => p.ONGId == ong.Id)
                .Include(p => p.Inscricoes)
                .ToListAsync();

            ViewBag.TotalProgramas = programas.Count;
            ViewBag.TotalInscricoes = programas.SelectMany(p => p.Inscricoes).Count();
            ViewBag.InscricoesPendentes = programas.SelectMany(p => p.Inscricoes).Count(i => i.Status == StatusInscricao.Pendente);

            return View(programas);
        }

        // GET: ONG/GerenciarProgramas
        public async Task<IActionResult> GerenciarProgramas()
        {
            var ong = await GetCurrentONGAsync();
            if (ong == null) return RedirectToAction("RegisterONG", "Account");

            var programas = await _context.ProgramasVoluntariado
                .Where(p => p.ONGId == ong.Id)
                .ToListAsync();

            return View(programas);
        }

        // GET: ONG/CriarPrograma
        public IActionResult CriarPrograma()
        {
            return View();
        }

        // POST: ONG/CriarPrograma
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CriarPrograma(ProgramaVoluntariado programa)
        {
            var ong = await GetCurrentONGAsync();
            if (ong == null) return RedirectToAction("RegisterONG", "Account");

            if (ModelState.IsValid)
            {
                programa.ONGId = ong.Id;
                _context.Add(programa);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(GerenciarProgramas));
            }
            return View(programa);
        }

        // GET: ONG/EditarPrograma/5
        public async Task<IActionResult> EditarPrograma(int? id)
        {
            if (id == null) return NotFound();

            var programa = await _context.ProgramasVoluntariado.FindAsync(id);
            if (programa == null) return NotFound();

            var ong = await GetCurrentONGAsync();
            if (programa.ONGId != ong.Id) return Forbid(); // Garante que a ONG só edite seus próprios programas

            return View(programa);
        }

        // POST: ONG/EditarPrograma/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarPrograma(int id, ProgramaVoluntariado programa)
        {
            if (id != programa.Id) return NotFound();

            var ong = await GetCurrentONGAsync();
            if (programa.ONGId != ong.Id) return Forbid();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(programa);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.ProgramasVoluntariado.Any(e => e.Id == id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(GerenciarProgramas));
            }
            return View(programa);
        }

        // GET: ONG/DeletarPrograma/5
        public async Task<IActionResult> DeletarPrograma(int? id)
        {
            if (id == null) return NotFound();

            var programa = await _context.ProgramasVoluntariado
                .FirstOrDefaultAsync(m => m.Id == id);
            if (programa == null) return NotFound();

            var ong = await GetCurrentONGAsync();
            if (programa.ONGId != ong.Id) return Forbid();

            return View(programa);
        }

        // POST: ONG/DeletarPrograma/5
        [HttpPost, ActionName("DeletarPrograma")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletarProgramaConfirmado(int id)
        {
            var programa = await _context.ProgramasVoluntariado.FindAsync(id);
            var ong = await GetCurrentONGAsync();

            if (programa == null || programa.ONGId != ong.Id) return NotFound();

            _context.ProgramasVoluntariado.Remove(programa);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(GerenciarProgramas));
        }

        // GET: ONG/Solicitacoes
        public async Task<IActionResult> Solicitacoes()
        {
            var ong = await GetCurrentONGAsync();
            if (ong == null) return RedirectToAction("RegisterONG", "Account");

            // Busca todas as inscrições para os programas desta ONG
            var inscricoes = await _context.Inscricoes
                .Include(i => i.Programa)
                .Include(i => i.Usuario)
                .Where(i => i.Programa.ONGId == ong.Id)
                .OrderByDescending(i => i.DataInscricao)
                .ToListAsync();

            return View(inscricoes);
        }

        // POST: ONG/AprovarInscricao/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AprovarInscricao(int id)
        {
            var inscricao = await _context.Inscricoes.Include(i => i.Programa).FirstOrDefaultAsync(i => i.Id == id);
            if (inscricao == null) return NotFound();

            var ong = await GetCurrentONGAsync();
            if (inscricao.Programa.ONGId != ong.Id) return Forbid();

            inscricao.Status = StatusInscricao.Aprovado;
            _context.Update(inscricao);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Solicitacoes));
        }

        // POST: ONG/RecusarInscricao/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RecusarInscricao(int id)
        {
            var inscricao = await _context.Inscricoes.Include(i => i.Programa).FirstOrDefaultAsync(i => i.Id == id);
            if (inscricao == null) return NotFound();

            var ong = await GetCurrentONGAsync();
            if (inscricao.Programa.ONGId != ong.Id) return Forbid();

            inscricao.Status = StatusInscricao.Recusado;
            _context.Update(inscricao);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Solicitacoes));
        }
    }
}
