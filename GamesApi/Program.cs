using System.Text;
using GamesApi.Data;
using EntityGraphQL.AspNet;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using EntityGraphQL.Schema.Models;
using GamesApi.Controllers.GraphQL;

// https://learn.microsoft.com/ru-ru/aspnet/core/tutorials/first-web-api

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "GamesApi", Version = "v1" });
    c.AddSecurityDefinition("userAuth", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "API User Auth"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "userAuth"
                }
            },
            Array.Empty<string>()
        },

    });

});
builder.Services.AddDbContext<VideoGamesContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("VideoGames")
    )
);
builder.Services.AddGraphQLSchema<VideoGamesContext>(options =>
{
    options.ConfigureSchema = schema =>
    {
        schema.AddMutationsFrom<GameMutations>();
        schema.AddMutationsFrom<GenreMutations>();
        schema.AddMutationsFrom<PlatformMutations>();
        schema.AddMutationsFrom<PublisherMutations>();
        schema.AddMutationsFrom<RegionMutations>();
    };
});
builder.Services.AddDbContext<UsersContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("VideoGames")
    )
);
builder.Services.AddAuthorization();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
    options.TokenValidationParameters = new()
    {
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["Auth:ISSUER"],
        ValidateAudience = true,
        ValidAudience = builder.Configuration["Auth:AUDIENCE"],
        ValidateLifetime = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Auth:KEY"]!)),
        ValidateIssuerSigningKey = true
    }
);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context1 = services.GetRequiredService<VideoGamesContext>();
    context1.Database.EnsureCreated();
    var context2 = services.GetRequiredService<UsersContext>();
    context2.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapGraphQL<VideoGamesContext>();

app.Run();
