using PowerFit.Models;
using PowerFit.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace PowerFit.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<Usuario> _userManager;
        private readonly SignInManager<Usuario> _signInManager;

        public AccountController(
            UserManager<Usuario> userManager,
            SignInManager<Usuario> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        private async Task<Usuario?> GetCurrentUserAsync()
        {
            return await _userManager.GetUserAsync(User);
        }

        private static (bool isValid, string? error) ValidatePhotoFile(IFormFile file)
        {
            var extensoesPermitidas = new[] { ".jpg", ".png", ".gif", ".jpeg", ".webp" };
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!extensoesPermitidas.Contains(ext))
                return (false, "Apenas imagens sao permitidas (.jpg, .png, .gif, .jpeg, .webp)");

            if (file.Length > 2 * 1024 * 1024)
                return (false, "A imagem deve ter no maximo 2MB");

            return (true, null);
        }

        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (!ModelState.IsValid) return View(model);

            var resultado = await _signInManager.PasswordSignInAsync(
                model.Email, model.Senha, isPersistent: model.LembrarMe, lockoutOnFailure: false);

            if (resultado.Succeeded)
            {
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);
                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError(string.Empty, "Email ou senha invalidos");
            return View(model);
        }

        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var usuario = new Usuario
            {
                UserName = model.Email,
                Email = model.Email,
                NomeCompleto = model.NomeCompleto,
                DataCadastro = DateTime.UtcNow,
                EmailConfirmed = true,
                Telefone = model.Telefone,
                DataNascimento = model.DataNascimento,
                Cpf = model.Cpf,
                Altura = model.Altura,
                Peso = model.Peso,
                Objetivo = model.Objetivo
            };

            var resultado = await _userManager.CreateAsync(usuario, model.Senha);

            if (resultado.Succeeded)
            {
                await _userManager.AddToRoleAsync(usuario, "User");
                await _signInManager.SignInAsync(usuario, isPersistent: false);
                TempData["Sucesso"] = "Cadastro realizado com sucesso! Bem-vindo a PowerFit!";
                return RedirectToAction("Index", "Home");
            }

            foreach (var erro in resultado.Errors)
                ModelState.AddModelError(string.Empty, erro.Description);

            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken, Authorize]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet, Authorize]
        public async Task<IActionResult> Perfil()
        {
            var usuario = await GetCurrentUserAsync();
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

        [HttpGet, Authorize]
        public async Task<IActionResult> EditarPerfil()
        {
            var usuario = await GetCurrentUserAsync();
            if (usuario == null) return NotFound();

            var vm = new EditarPerfilViewModel
            {
                NomeCompleto = usuario.NomeCompleto,
                Bio = usuario.Bio,
                FotoAtual = usuario.FotoPerfil,
                Telefone = usuario.Telefone,
                DataNascimento = usuario.DataNascimento,
                Cpf = usuario.Cpf,
                ContatoEmergencia = usuario.ContatoEmergencia,
                ObservacoesMedicas = usuario.ObservacoesMedicas,
                Altura = usuario.Altura,
                Peso = usuario.Peso,
                Objetivo = usuario.Objetivo
            };
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken, Authorize]
        public async Task<IActionResult> EditarPerfil(EditarPerfilViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var usuario = await GetCurrentUserAsync();
            if (usuario == null) return NotFound();

            usuario.NomeCompleto = model.NomeCompleto;
            usuario.Bio = model.Bio;
            usuario.Telefone = model.Telefone;
            usuario.DataNascimento = model.DataNascimento;
            usuario.Cpf = model.Cpf;
            usuario.ContatoEmergencia = model.ContatoEmergencia;
            usuario.ObservacoesMedicas = model.ObservacoesMedicas;
            usuario.Altura = model.Altura;
            usuario.Peso = model.Peso;
            usuario.Objetivo = model.Objetivo;

            if (model.FotoArquivo != null && model.FotoArquivo.Length > 0)
            {
                var (isValid, error) = ValidatePhotoFile(model.FotoArquivo);
                if (!isValid)
                {
                    ModelState.AddModelError("FotoArquivo", error!);
                    model.FotoAtual = usuario.FotoPerfil;
                    return View(model);
                }

                using var ms = new MemoryStream();
                await model.FotoArquivo.CopyToAsync(ms);
                usuario.FotoPerfil = ms.ToArray();
            }

            await _userManager.UpdateAsync(usuario);
            TempData["Sucesso"] = "Perfil atualizado com sucesso!";
            return RedirectToAction("Perfil");
        }
    }
}
