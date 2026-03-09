using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Security.Claims;
using System.Text;
using TodoApp.Application.DTOs.Auth;
using TodoApp.Application.DTOs.Tasks;
using TodoApp.Application.Repositories;
using TodoApp.Application.Services;
using TodoApp.Infrastructure;
using TodoApp.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Configure Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "TodoApp API",
        Version = "v1",
        Description = "A simple Todo API with JWT authentication"
    });

    // Add JWT Authentication to Swagger
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token.\n\nExample: 'Bearer eyJhbGc...'",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    options.AddSecurityRequirement(_ => new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecuritySchemeReference("Bearer", null),
            new List<string>()
        }
    });
});
builder.Services.AddHttpContextAccessor();

// Configure Database
if (builder.Environment.IsEnvironment("Testing"))
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseInMemoryDatabase("TodoAppApiIntegrationDb"));
}
else
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
}

// Configure JWT Settings
var jwtSettings = new JwtTokenSettings
{
    SecretKey = builder.Configuration["JwtSettings:SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey is not configured"),
    Issuer = builder.Configuration["JwtSettings:Issuer"] ?? throw new InvalidOperationException("JWT Issuer is not configured"),
    Audience = builder.Configuration["JwtSettings:Audience"] ?? throw new InvalidOperationException("JWT Audience is not configured"),
    ExpirationMinutes = int.Parse(builder.Configuration["JwtSettings:ExpirationMinutes"] ?? "120")
};
builder.Services.AddSingleton(jwtSettings);

// Register Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ITodoItemRepository, TodoItemRepository>();

// Register Services
builder.Services.AddScoped<JwtTokenService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<TodoService>();

// Configure Authentication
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
        ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
        ValidAudience = builder.Configuration["JwtSettings:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
            builder.Configuration["JwtSettings:SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey is not configured")))
    };
});

builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "TodoApp API v1");
        options.RoutePrefix = "swagger";
        options.DocumentTitle = "TodoApp API Documentation";
    });
}

app.UseHttpsRedirection();
app.UseAuthentication();

app.Use(async (context, next) =>
{
    if (context.User.Identity?.IsAuthenticated == true && TryGetUserId(context, out var userId))
    {
        var userRepository = context.RequestServices.GetRequiredService<IUserRepository>();
        var currentUser = await userRepository.GetByIdAsync(userId);
        if (currentUser != null)
        {
            context.Items["CurrentUser"] = currentUser;
        }
    }

    await next();
});

app.UseAuthorization();


app.MapPost("/api/auth/register", (RegisterDto registerDto, AuthService authService) =>
{
    try
    {
        var response = authService.Register(registerDto);
        return Results.Ok(response);
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { message = ex.Message });
    }
})
.WithName("Register");
app.MapPost("/api/auth/login", (LoginDto loginDto, AuthService authService) =>
{
    try
    {
        var response = authService.Login(loginDto);
        return Results.Ok(response);
    }
    catch (Exception)
    {
        return Results.Unauthorized();
    }
})
.WithName("Login");

app.MapGet("/api/todos", (HttpContext httpContext, TodoService todoService) =>
{
    if (!TryGetCurrentUserId(httpContext, out var userId))
    {
        return Results.Unauthorized();
    }

    var todos = todoService.GetTodoItems(userId);
    return Results.Ok(todos);
})
.RequireAuthorization();

app.MapPost("/api/todos", (TodoItemCreateDto todoItemCreateDto, HttpContext httpContext, TodoService todoService) =>
{
    try
    {
        if (!TryGetCurrentUserId(httpContext, out var userId))
        {
            return Results.Unauthorized();
        }

        var todo = todoService.CreateTodoItem(userId, todoItemCreateDto);
        return Results.Ok(todo);
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { message = ex.Message });
    }
})
.RequireAuthorization();

app.MapPut("/api/todos/{id:guid}", (Guid id, TodoItemUpdateDto todoItemUpdateDto, HttpContext httpContext, TodoService todoService) =>
{
    try
    {
        if (!TryGetCurrentUserId(httpContext, out var userId))
        {
            return Results.Unauthorized();
        }

        var todo = todoService.UpdateTodoItem(userId, id, todoItemUpdateDto);
        return Results.Ok(todo);
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { message = ex.Message });
    }
})
.RequireAuthorization();

app.MapDelete("/api/todos/{id:guid}", (Guid id, HttpContext httpContext, TodoService todoService) =>
{
    try
    {
        if (!TryGetCurrentUserId(httpContext, out var userId))
        {
            return Results.Unauthorized();
        }

        todoService.DeleteTodoItem(userId, id);
        return Results.NoContent();
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { message = ex.Message });
    }
})
.RequireAuthorization();

static bool TryGetUserId(HttpContext httpContext, out Guid userId)
{
    userId = Guid.Empty;

    var userIdClaim = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
    return Guid.TryParse(userIdClaim, out userId);
}

static bool TryGetCurrentUserId(HttpContext httpContext, out Guid userId)
{
    userId = Guid.Empty;

    if (httpContext.Items["CurrentUser"] is TodoApp.Domain.Entities.User currentUser)
    {
        userId = currentUser.Id;
        return true;
    }

    return false;
}

app.Run();

public partial class Program { }

