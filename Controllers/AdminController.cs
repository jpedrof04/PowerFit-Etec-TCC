using PowerFit.Models;
using PowerFit.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PowerFit.Data;
using Microsoft.EntityFrameworkCore;

namespace PowerFit.Controllers
{
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class AdminController : Controller
    {
        private readonly UserManager<Usuario> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly AppDbContext _context;

        public AdminController(
            UserManager<Usuario> userManager,
            RoleManager<IdentityRole> roleManager,
            AppDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var usuarios = await _userManager.Users.ToListAsync();
            ViewBag.TotalMembros = usuarios.Count;
            ViewBag.TotalAtivos = usuarios.Count(u => u.Ativo);
            ViewBag.TotalInativos = usuarios.Count(u => !u.Ativo);

            var usersCount = (await _userManager.GetUsersInRoleAsync("User")).Count;
            var adminCount = (await _userManager.GetUsersInRoleAsync("Admin")).Count;
            ViewBag.TotalAlunos = usersCount;
            ViewBag.TotalAdmins = adminCount;

            var planos = usuarios.GroupBy(u => u.Plano)
                .Select(g => new { Plano = g.Key, Count = g.Count() })
                .ToDictionary(x => x.Plano, x => x.Count);
            ViewBag.Planos = planos;

            var recentes = usuarios.OrderByDescending(u => u.DataCadastro).Take(5).ToList();
            ViewBag.MembrosRecentes = recentes;

            var hoje = DateTime.Today;
            var vencendoHoje = usuarios.Count(u => u.DataVencimento.HasValue && u.DataVencimento.Value.Date == hoje);
            ViewBag.VencendoHoje = vencendoHoje;

            return View();
        }

        public async Task<IActionResult> Membros(string? busca, string? plano, bool? ativo)
        {
            var query = _userManager.Users.AsQueryable();

            if (!string.IsNullOrEmpty(busca))
                query = query.Where(u => u.NomeCompleto.Contains(busca) || u.Email!.Contains(busca));

            if (!string.IsNullOrEmpty(plano) && Enum.TryParse<PlanoMembro>(plano, out var planoEnum))
                query = query.Where(u => u.Plano == planoEnum);

            if (ativo.HasValue)
                query = query.Where(u => u.Ativo == ativo.Value);

            var usuarios = await query.OrderByDescending(u => u.DataCadastro).ToListAsync();

            var listaComRoles = new List<(Usuario Usuario, IList<string> Roles)>();
            foreach (var u in usuarios)
            {
                var roles = await _userManager.GetRolesAsync(u);
                listaComRoles.Add((u, roles));
            }

            ViewBag.Membros = listaComRoles;
            ViewBag.Busca = busca;
            ViewBag.FiltroPlano = plano;
            ViewBag.FiltroAtivo = ativo;
            ViewBag.EhSuperAdmin = User.IsInRole("SuperAdmin");

            return View();
        }

        public async Task<IActionResult> DetalhesMembro(string id)
        {
            var usuario = await _userManager.FindByIdAsync(id);
            if (usuario == null) return NotFound();

            var roles = await _userManager.GetRolesAsync(usuario);

            var vm = new PerfilViewModel
            {
                NomeCompleto = usuario.NomeCompleto,
                Email = usuario.Email ?? "",
                Bio = usuario.Bio,
                FotoPerfil = usuario.FotoPerfil,
                DataCadastro = usuario.DataCadastro,
                Perfil = roles.FirstOrDefault() ?? "User",
                Telefone = usuario.Telefone,
                DataNascimento = usuario.DataNascimento,
                Cpf = usuario.Cpf,
                ContatoEmergencia = usuario.ContatoEmergencia,
                ObservacoesMedicas = usuario.ObservacoesMedicas,
                Plano = usuario.Plano,
                DataVencimento = usuario.DataVencimento,
                Altura = usuario.Altura,
                Peso = usuario.Peso,
                Objetivo = usuario.Objetivo,
                Ativo = usuario.Ativo
            };

            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> AlterarPlano(string userId, PlanoMembro plano, DateTime? dataVencimento)
        {
            var usuario = await _userManager.FindByIdAsync(userId);
            if (usuario == null)
            {
                TempData["Erro"] = "Membro nao encontrado.";
                return RedirectToAction("Membros");
            }

            usuario.Plano = plano;
            if (dataVencimento.HasValue)
                usuario.DataVencimento = dataVencimento;

            await _userManager.UpdateAsync(usuario);
            TempData["Sucesso"] = $"Plano de {usuario.NomeCompleto} alterado para {plano}.";
            return RedirectToAction("DetalhesMembro", new { id = userId });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> AlternarAtivo(string userId)
        {
            var usuario = await _userManager.FindByIdAsync(userId);
            if (usuario == null)
            {
                TempData["Erro"] = "Membro nao encontrado.";
                return RedirectToAction("Membros");
            }

            usuario.Ativo = !usuario.Ativo;
            await _userManager.UpdateAsync(usuario);

            var status = usuario.Ativo ? "ativado" : "desativado";
            TempData["Sucesso"] = $"{usuario.NomeCompleto} foi {status}.";
            return RedirectToAction("Membros");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> PromoverAdmin(string userId)
        {
            var usuario = await _userManager.FindByIdAsync(userId);
            if (usuario == null)
            {
                TempData["Erro"] = "Usuario nao encontrado.";
                return RedirectToAction("Membros");
            }

            var roles = await _userManager.GetRolesAsync(usuario);
            if (roles.Contains("SuperAdmin"))
            {
                TempData["Erro"] = "Nao e possivel alterar um Super Admin.";
                return RedirectToAction("Membros");
            }

            if (!roles.Contains("Admin"))
            {
                await _userManager.RemoveFromRoleAsync(usuario, "User");
                await _userManager.AddToRoleAsync(usuario, "Admin");
                TempData["Sucesso"] = $"{usuario.NomeCompleto} agora e Administrador.";
            }
            else
            {
                TempData["Aviso"] = "Este usuario ja e Administrador.";
            }

            return RedirectToAction("Membros");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> RebaixarUser(string userId)
        {
            var usuario = await _userManager.FindByIdAsync(userId);
            if (usuario == null)
            {
                TempData["Erro"] = "Usuario nao encontrado.";
                return RedirectToAction("Membros");
            }

            var roles = await _userManager.GetRolesAsync(usuario);
            if (roles.Contains("SuperAdmin"))
            {
                TempData["Erro"] = "Nao e possivel alterar um Super Admin.";
                return RedirectToAction("Membros");
            }

            var usuarioAtual = await _userManager.GetUserAsync(User);
            if (usuarioAtual?.Id == userId)
            {
                TempData["Erro"] = "Voce nao pode alterar sua propria role.";
                return RedirectToAction("Membros");
            }

            if (roles.Contains("Admin"))
            {
                await _userManager.RemoveFromRoleAsync(usuario, "Admin");
                await _userManager.AddToRoleAsync(usuario, "User");
                TempData["Sucesso"] = $"{usuario.NomeCompleto} agora e Usuario comum.";
            }

            return RedirectToAction("Membros");
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ExcluirUsuario(string userId)
        {
            var usuario = await _userManager.FindByIdAsync(userId);
            if (usuario == null)
            {
                TempData["Erro"] = "Usuario nao encontrado.";
                return RedirectToAction("Membros");
            }

            var roles = await _userManager.GetRolesAsync(usuario);
            if (roles.Contains("SuperAdmin"))
            {
                TempData["Erro"] = "Nao e possivel excluir um Super Admin.";
                return RedirectToAction("Membros");
            }

            var usuarioAtual = await _userManager.GetUserAsync(User);
            if (usuarioAtual?.Id == userId)
            {
                TempData["Erro"] = "Voce nao pode excluir a si mesmo.";
                return RedirectToAction("Membros");
            }

            var resultado = await _userManager.DeleteAsync(usuario);
            if (resultado.Succeeded)
                TempData["Sucesso"] = $"Membro {usuario.NomeCompleto} foi excluido.";
            else
                TempData["Erro"] = "Erro ao excluir membro.";

            return RedirectToAction("Membros");
        }
    }
}
