var builder = WebApplication.CreateBuilder(args);

// ✅ Agregar servicios MVC
builder.Services.AddControllersWithViews();

// 🔥 CONFIGURAR SESIÓN
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(15); // ⏱ sesión activa 15 min
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// 🔧 CONFIGURACIÓN DEL PIPELINE
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles(); // CSS, JS, imágenes

app.UseRouting();

// 🔥 ACTIVAR SESIÓN
app.UseSession();

app.UseAuthorization();

// 🔥 RUTA POR DEFECTO (CAMBIO CLAVE AQUÍ)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();