var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddSingleton<Resunet.DAL.IAuthDAL, Resunet.DAL.AuthDAL>();
builder.Services.AddSingleton<Resunet.DAL.IDbSessionDAL, Resunet.DAL.DbSessionDAL>();
builder.Services.AddSingleton<Resunet.DAL.IUserTokenDAL, Resunet.DAL.UserTokenDAL>();
builder.Services.AddSingleton<Resunet.DAL.IProfileDAL, Resunet.DAL.ProfileDAL>();
builder.Services.AddSingleton<Resunet.DAL.ISkillDAL, Resunet.DAL.SkillDAL>();
builder.Services.AddSingleton<Resunet.DAL.IPostDAL, Resunet.DAL.PostDAL>();

builder.Services.AddScoped<Resunet.BL.Auth.IAuth, Resunet.BL.Auth.Auth>();
builder.Services.AddSingleton<Resunet.BL.Auth.IEncrypt, Resunet.Deps.Encrypt>();
builder.Services.AddSingleton<Resunet.BL.Profile.IProfile, Resunet.BL.Profile.Profile>();
builder.Services.AddSingleton<Resunet.BL.Resume.IResume, Resunet.BL.Resume.Resume>();
builder.Services.AddScoped<Resunet.BL.Auth.ICurrentUser, Resunet.BL.Auth.CurrentUser>();
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddMvc(); //.AddSessionStateTempDataProvider();
builder.Services.AddScoped<Resunet.BL.Auth.IDbSession, Resunet.BL.Auth.DbSession>();
builder.Services.AddScoped<Resunet.BL.General.IWebCookie, Resunet.Deps.WebCookie>();
builder.Services.AddSingleton<Resunet.BL.Profile.ISkill, Resunet.BL.Profile.Skill>();
builder.Services.AddSingleton<Resunet.BL.Data.IPost, Resunet.BL.Data.Post>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
    app.UseWebAssemblyDebugging();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.UseBlazorFrameworkFiles();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();