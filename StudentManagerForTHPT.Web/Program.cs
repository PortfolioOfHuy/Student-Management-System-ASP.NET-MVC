using StudentManagerForTHPT.BLL.Interface;
using StudentManagerForTHPT.DAL; // để gọi AddPersistence

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddPersistence(builder.Configuration);   // <-- gắn DbContext
// Program.cs (Web)
builder.Services.AddControllersWithViews()
    .AddMvcOptions(opt =>
    {
        opt.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
    });


builder.Services.AddScoped<IGradeService, GradeService>();

var app = builder.Build();
// pipeline mặc định
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();
