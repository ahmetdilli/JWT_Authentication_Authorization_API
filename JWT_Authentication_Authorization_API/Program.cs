using JWT_Authentication_Authorization_API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


builder.Services.AddSwaggerGen(options =>
{
    //Swagger da Authorize butonu gelmesi için gerekli ayarlar
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT token giriniz. Örnek: Bearer eyJhbGciOiJIUzI1NiIs..."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
       {
           new OpenApiSecurityScheme
           {
               Reference = new OpenApiReference
               {
                   Type = ReferenceType.SecurityScheme,
                   Id = "Bearer"
               }
           },
           Array.Empty<string>()
       }
    });
    //
});

builder.Services.AddControllers();
builder.Services.AddScoped<JwtService>();

var key = builder.Configuration["Jwt:Key"];

//Jwt Authentication ayarlarý
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = builder.Configuration["Jwt:Issuer"],
                ValidAudience = builder.Configuration["Jwt:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
            };
        });

//Authorization ayarlarý
builder.Services.AddAuthorization(opt =>
{
    //Policy ile hem admin rolüne sahip olmalý hem de isProduct claimine sahip olmalý þartýný ekledik.
    opt.AddPolicy("AdminPolicy", policy =>
    {
        policy.RequireRole("Admin");              //Hem admin rolüne sahip olmalý 
        policy.RequireClaim("isProduct", "true"); //Hem de isProduct claimine sahip olmalý
    });
});


var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    //Swagger ýn eklenmesi için ayarlar
    app.UseSwaggerUI(opt =>
    {
        opt.SwaggerEndpoint("/swagger/v1/swagger.json", "Product API Swagger V1");
        opt.RoutePrefix = "swagger";
    });
}

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
