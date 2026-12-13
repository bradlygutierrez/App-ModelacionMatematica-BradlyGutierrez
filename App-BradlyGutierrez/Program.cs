using Infraestructura.IOC;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();


builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                                    .AddCookie(option =>
                                    {
                                        option.LoginPath = "/Administracion/Acceso/Login";
                                        option.ExpireTimeSpan = TimeSpan.FromHours(8);
                                        option.SlidingExpiration = true; //Para que se renueve el tiempo de expiracion con cada peticion
                                    });

//Inyectar dependencias de los servicios y repositorios
builder.Services.InyectarDependencias(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.Use(async (context, next) =>
{
    if (context.Request.Path == "/")
    {
        if (context.User.Identity != null && context.User.Identity.IsAuthenticated)
        {
            context.Response.Redirect("/Home/Index");
        }
        else
        {
            context.Response.Redirect("/Administracion/Acceso/Login");
        }
        return;
    }
    await next();
});


app.MapStaticAssets();

//Administracion Area
app.MapAreaControllerRoute(
    name: "AdministracionAreas",
    areaName: "Administracion",
    pattern: "Administracion/{controller=Acceso}/{action=Login}/{id?}");

//Catalogos Area
app.MapAreaControllerRoute(
    name: "CatalogosAreas",
    areaName: "Catalogos",
    pattern: "Catalogos/{controller=Home}/{action=Index}/{id?}");


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
    //.WithStaticAssets();

app.Run();
