using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using CRUD_QRVALIDATE.Data;
using CRUD_QRVALIDATE.Repository;
using CRUD_QRVALIDATE.Interface;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// CONFIGURAR NUESTRA COOKIE DE AUTENTICACION =================
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(option => {
        option.LoginPath = "/login/Index";
        option.ExpireTimeSpan = TimeSpan.FromMinutes(20);
        //option.AccessDeniedPath = "/Home";
    });
// BORRAR CACHE
builder.Services.AddControllersWithViews(options => {
    options.Filters.Add(
            new ResponseCacheAttribute
            {
                NoStore = true,
                Location = ResponseCacheLocation.None,
            }
        );
});

// Configurar la política de autorización
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("PermisoValidacionQR", policy =>
        policy.RequireClaim("Permission", "Validacion QR"));

    options.AddPolicy("PermisoBD", policy =>
        policy.RequireClaim("Permission", "Base de datos"));
    options.AddPolicy("Delete", policy =>
       policy.RequireClaim("Permission", "Eliminar"));
});

//CONEXION PARA LA BD VALIDACION QE
builder.Services.AddDbContext<ContextDB>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("conexion")));
// Configurar la segunda conexión (SecondConnection)
builder.Services.AddDbContext<ContextLabel>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("conexion2")));

builder.Services.AddScoped<UsersRepository>();
builder.Services.AddScoped<IssuesRepository>();
builder.Services.AddScoped<JulianRepository>();
builder.Services.AddScoped<ContainersRepository>();
builder.Services.AddScoped<Historial, HistorialService>();
builder.Services.AddScoped<CustomerRepository>();
builder.Services.AddScoped<SuppliersRepository>();
builder.Services.AddScoped<PartNumbersRepository>();
builder.Services.AddScoped<MasterViewRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}");

app.Run();
