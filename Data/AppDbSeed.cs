using PowerFit.Models;
using Microsoft.AspNetCore.Identity;

namespace PowerFit.Data
{
    public class AppDbSeed
    {
        public static async Task InicializarAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<Usuario>>();
            await SeedRolesEUsuarios(roleManager, userManager);
        }

        public static async Task InicializarComContextoAsync(AppDbContext db)
        {
            var roleStore = new Microsoft.AspNetCore.Identity.EntityFrameworkCore.RoleStore<IdentityRole>(db);
            var userStore = new Microsoft.AspNetCore.Identity.EntityFrameworkCore.UserStore<Usuario>(db);

            var roleManager = new RoleManager<IdentityRole>(
                roleStore,
                new IRoleValidator<IdentityRole>[] { new RoleValidator<IdentityRole>()},
                new UpperInvariantLookupNormalizer(),
                new IdentityErrorDescriber(),
                null!
            );

            var userManager = new UserManager<Usuario>(
                userStore,
                null!,
                new PasswordHasher<Usuario>(),
                new IUserValidator<Usuario>[] { new UserValidator<Usuario>() },
                new IPasswordValidator<Usuario>[] { new PasswordValidator<Usuario>() },
                new UpperInvariantLookupNormalizer(),
                new IdentityErrorDescriber(),
                null!,
                null!);

            await SeedRolesEUsuarios(roleManager, userManager);
            await db.SaveChangesAsync();
        }

        private static async Task SeedRolesEUsuarios(
            RoleManager<IdentityRole> roleManager,
            UserManager<Usuario> userManager)
        {
            foreach (var role in new[] { "SuperAdmin", "Admin", "User" })
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            await CriarUsuarioSeNaoExistir(userManager,
                email: "super@powerfit.com",
                senha: "Super@123",
                nome: "Super Admin",
                bio: "Conta de super administrador",
                role: "SuperAdmin"
            );

            await CriarUsuarioSeNaoExistir(userManager,
                email: "admin@powerfit.com",
                senha: "Admin@123",
                nome: "Admin PowerFit",
                bio: "Conta de admin",
                role: "Admin"
            );

            await CriarUsuarioSeNaoExistir(userManager,
                email: "aluno@powerfit.com",
                senha: "Aluno@123",
                nome: "Aluno Teste",
                bio: "Conta de aluno",
                role: "User"
            );
        }

        private static async Task CriarUsuarioSeNaoExistir(
            UserManager<Usuario> userManager,
            string email, string senha, string nome, string bio, string role)
        {
            if (await userManager.FindByEmailAsync(email) != null) return;

            var user = new Usuario
            {
                UserName = email,
                Email = email,
                NomeCompleto = nome,
                EmailConfirmed = true,
                DataCadastro = DateTime.Now,
                Bio = bio
            };

            var resultado = await userManager.CreateAsync(user, senha);
            if (resultado.Succeeded)
                await userManager.AddToRoleAsync(user, role);
        }
    }
}
