using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore; // // Importa as funções do Banco de Dados
using OficinaSystem.Data; // // Importa a pasta onde você criou o ApplicationDbContext



var builder = WebApplication.CreateBuilder(args);
// 1. Busca a String de Conexão que acabamos de escrever no appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// 2. Registra o Contexto do Banco de Dados no projeto
// Isso permite que os Controllers usem o banco de dados via 'Injeção de Dependência'
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
// // Aqui configuramos o Identity para usar o nosso banco e os controles padrão de UI
builder.Services.AddDefaultIdentity<IdentityUser>(options => {
    options.SignIn.RequireConfirmedAccount = false; // // Desabilita confirmação por e-mail para facilitar o teste
    options.Password.RequireDigit = false; // // Deixa a senha mais simples por enquanto
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
})
.AddRoles<IdentityRole>() // // Habilita o uso de Perfis (Admin, Cliente)
.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews();

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();
// // Criação da hierarquia completa da Oficina para fechar o Item 4
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    string[] roles = { "Admin", "Dono", "Mecanico", "Cliente" };

    foreach (var role in roles)
    {
        // Forçamos o sistema a verificar e criar de forma síncrona para garantir o registro
        if (!roleManager.RoleExistsAsync(role).GetAwaiter().GetResult())
        {
            roleManager.CreateAsync(new IdentityRole(role)).Wait();
        }
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// // IMPORTANTE: A ordem aqui importa! Primeiro autentica, depois autoriza.
app.UseAuthentication(); // // Adicione esta linha se não estiver aí
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages(); // // Adicione esta linha aqui embaixo

app.Run();
