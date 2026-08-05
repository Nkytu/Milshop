using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Milshop.Api.Services;
using Milshop.Core.Services;
using Milshop.Core.Services.Interface;
using Milshop.Core.UseCase;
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

builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IProdutoRepository, ProdutoRepository>();
builder.Services.AddScoped<IFavoritoRepository, FavoritoRepository>();
builder.Services.AddScoped<IProdutoImagemRepository, ProdutoImagemRepository>();

builder.Services.AddScoped<IEnviaTokenUseCase, EnviaTokenUseCase>();
builder.Services.AddScoped<ILoginComTokenUseCase, LoginComTokenUseCase>();

builder.Services.AddScoped<ICadastrarUsuarioUseCase, CadastrarUsuarioUseCase>();
builder.Services.AddScoped<IInformaPerfilUsuarioUseCase, InformaPerfilUsuarioUseCase>();
builder.Services.AddScoped<IAtualizarPerfilUsuarioUseCase, AtualizarPerfilUsuarioUseCase>();
builder.Services.AddScoped<IRemoveUsuarioUseCase, RemoveUsuarioUseCase>();

builder.Services.AddScoped<IObterTodosProdutoUseCase, ObterTodosProdutoUseCase>();
builder.Services.AddScoped<IObterDestaquesProdutoUseCase, ObterDestaquesProdutoUseCase>();
builder.Services.AddScoped<IAtualizarDestaquesUseCase, AtualizarDestaquesUseCase>();
builder.Services.AddScoped<IObterFiltrosProdutoUseCase, ObterFiltrosProdutoUseCase>();
builder.Services.AddScoped<IObterPorIdProdutoUseCase, ObterPorIdProdutoUseCase>();
builder.Services.AddScoped<IObterMeusProdutoUseCase, ObterMeusProdutoUseCase>();
builder.Services.AddScoped<IAdicionarProdutoUseCase, AdicionarProdutoUseCase>();
builder.Services.AddScoped<IAtualizarProdutoUseCase, AtualizarProdutoUseCase>();
builder.Services.AddScoped<IExcluirProdutoUseCase, ExcluirProdutoUseCase>();

builder.Services.AddScoped<IObterFavoritosUseCase, ObterFavoritosUseCase>();
builder.Services.AddScoped<IVerificarFavoritoUseCase, VerificarFavoritoUseCase>();
builder.Services.AddScoped<IAdicionarFavoritoUseCase, AdicionarFavoritoUseCase>();
builder.Services.AddScoped<IRemoverFavoritoUseCase, RemoverFavoritoUseCase>();

builder.Services.AddScoped<IAdicionarProdutoImagemUseCase, AdicionarProdutoImagemUseCase>();
builder.Services.AddScoped<IObterProdutoImagemUseCase, ObterProdutoImagemUseCase>();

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
