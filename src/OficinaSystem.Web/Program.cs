using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using OficinaSystem.Application;
using OficinaSystem.Application.Abstractions;
using OficinaSystem.Infrastructure;
using OficinaSystem.Infrastructure.Identity;
using OficinaSystem.Infrastructure.Persistence;
using OficinaSystem.Infrastructure.Persistence.Seed;
using OficinaSystem.Web.Seguranca;

var builder = WebApplication.CreateBuilder(args);

// Camadas da solução
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Usuário logado (lido do cookie no site ou do token JWT na API)
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUsuarioAtual, UsuarioAtualWeb>();

// Login com ASP.NET Core Identity + perfis (Admin, Mecanico, Cliente)
builder.Services.AddDefaultIdentity<IdentityUser>(IdentityConfig.ConfigurarOpcoes)
    .AddRoles<IdentityRole>()
    .AddErrorDescriber<IdentityErrorDescriberPtBr>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
});

// Token JWT para o aplicativo mobile
var jwt = builder.Configuration.GetSection("Jwt").Get<JwtOptions>() ?? new JwtOptions();
if (string.IsNullOrWhiteSpace(jwt.Chave) || jwt.Chave.Length < 32)
    throw new InvalidOperationException("Configure Jwt:Chave com pelo menos 32 caracteres (User Secrets ou variável de ambiente).");

builder.Services.AddSingleton(jwt);
builder.Services.AddSingleton<TokenService>();
builder.Services.AddAuthentication()
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Emissor,
            ValidateAudience = true,
            ValidAudience = jwt.Publico,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = jwt.ObterChave(),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });

// Site: exige login em todas as telas. API: exige token (definido nos próprios controllers).
// Exceções de negócio viram mensagens amigáveis (site) ou JSON (API).
builder.Services.AddControllersWithViews(options =>
{
    options.Conventions.Add(new ExigirLoginConvention());
    options.Filters.Add<ExcecoesAplicacaoFilter>();
});

// Libera as páginas do Identity (login, logout, etc.)
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AllowAnonymousToAreaFolder("Identity", "/Account");
});

// Documentação interativa da API (Swagger)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "OficinaSystem API",
        Version = "v1",
        Description = "API REST consumida pelo aplicativo mobile (clientes e mecânicos)."
    });
    options.DocInclusionPredicate((_, api) => api.RelativePath?.StartsWith("api/") == true);
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Faça login em /api/v1/auth/login e cole o token aqui."
    });
    options.AddSecurityRequirement(documento => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", documento)] = []
    });
});

builder.Services.AddHealthChecks().AddDbContextCheck<ApplicationDbContext>("banco");

var app = builder.Build();

// Banco + perfis + admin inicial (+ dados de demonstração em desenvolvimento)
using (var scope = app.Services.CreateScope())
{
    try
    {
        await DbSeeder.SeedAsync(scope.ServiceProvider);
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Erro ao preparar o banco de dados.");
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Páginas amigáveis de erro só no site (a API responde em JSON)
app.UseWhen(ctx => !ctx.Request.Path.StartsWithSegments("/api"),
    site => site.UseStatusCodePagesWithReExecute("/Home/CodigoStatus", "?codigo={0}"));

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.UseSwagger();
app.UseSwaggerUI(options => options.DocumentTitle = "OficinaSystem API");

app.MapHealthChecks("/health").AllowAnonymous();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();
