using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Milshop.Api.Services;
using Milshop.Core.Services.Interface;
using Milshop.Core.UseCase.Auth;
using Milshop.Core.UseCase.Favorito;
using Milshop.Core.UseCase.Produto;
using Milshop.Core.UseCase.ProdutoImagem;
using Milshop.Core.UseCase.Usuario;
using Milshop.Db.Model;
using Milshop.Db.Repository;
using Milshop.Db.Repository.Interface;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Name = "Authorization",
            Description = "Informe o token JWT: Bearer {seu token}"
        };

        return Task.CompletedTask;
    });

    options.AddOperationTransformer((operation, context, cancellationToken) =>
    {
        var permiteAnonimo = context.Description.ActionDescriptor.EndpointMetadata
            .OfType<IAllowAnonymous>().Any();

        if (!permiteAnonimo)
        {
            operation.Security ??= [];
            operation.Security.Add(new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", context.Document)] = []
            });
        }

        return Task.CompletedTask;
    });
});

builder.Services.AddDbContext<MilshopDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var jwtSection = builder.Configuration.GetSection("Jwt");
builder.Services.Configure<JwtSettings>(jwtSection);
var jwtSettings = jwtSection.Get<JwtSettings>()
    ?? throw new InvalidOperationException("JWT settings not configured");

builder.Services.AddSingleton(jwtSettings);
builder.Services.AddSingleton<ITokenService, TokenService>();
builder.Services.AddScoped<IEmailService, MockEmailService>();
builder.Services.AddScoped<IJwtService, JwtService>();

builder.Services.AddScoped<IProdutoRepository, ProdutoRepository>();
builder.Services.AddScoped<IFavoritoRepository, FavoritoRepository>();
builder.Services.AddScoped<IProdutoImagemRepository, ProdutoImagemRepository>();

builder.Services.AddScoped<RegisterUseCase>();
builder.Services.AddScoped<SendTokenUseCase>();
builder.Services.AddScoped<LoginWithTokenUseCase>();

builder.Services.AddScoped<ObterTodosProdutoUseCase>();
builder.Services.AddScoped<ObterDestaquesProdutoUseCase>();
builder.Services.AddScoped<AtualizarDestaquesUseCase>();
builder.Services.AddScoped<ObterFiltrosProdutoUseCase>();
builder.Services.AddScoped<ObterPorIdProdutoUseCase>();
builder.Services.AddScoped<ObterMeusProdutoUseCase>();
builder.Services.AddScoped<AdicionarProdutoUseCase>();
builder.Services.AddScoped<AtualizarProdutoUseCase>();
builder.Services.AddScoped<ExcluirProdutoUseCase>();

builder.Services.AddScoped<ObterFavoritosUseCase>();
builder.Services.AddScoped<VerificarFavoritoUseCase>();
builder.Services.AddScoped<AdicionarFavoritoUseCase>();
builder.Services.AddScoped<RemoverFavoritoUseCase>();

builder.Services.AddScoped<ObterPerfilUsuarioUseCase>();
builder.Services.AddScoped<AtualizarPerfilUsuarioUseCase>();
builder.Services.AddScoped<ObterTodosUsuarioUseCase>();
builder.Services.AddScoped<ObterPorIdUsuarioUseCase>();
builder.Services.AddScoped<RemoveUsuarioUseCase>();

builder.Services.AddScoped<AdicionarProdutoImagemUseCase>();
builder.Services.AddScoped<ObterProdutoImagemUseCase>();

builder.Services.AddHostedService<DestaqueJobHostedService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddIdentity<Usuario, IdentityRole>()
.AddEntityFrameworkStores<MilshopDbContext>()
.AddDefaultTokenProviders();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidAudience = jwtSettings.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key))
    };
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Milshop_Api v1");
        options.RoutePrefix = "swagger";
    });
}

app.UseCors("AllowFrontend");
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();