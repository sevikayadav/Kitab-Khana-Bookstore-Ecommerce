using Infra;
using Infra.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
var con = builder.Configuration.GetConnectionString("scon");
builder.Services.AddDbContextPool<BookContext>(opt => opt.UseLazyLoadingProxies().UseSqlServer(con));
builder.Services.AddScoped<IStoreRepo, StoreRepo>();
builder.Services.AddScoped<IMainCategoryRepo, MainCategoryRepo>();
builder.Services.AddScoped<ISubCategoryRepo, SubCategoryRepo>();
builder.Services.AddScoped<IDispatchAgencyRepo, DispatchAgencyRepo>();
builder.Services.AddScoped<IBookRepo, BookRepo>();
builder.Services.AddScoped<IAuthorRepo, AuthorRepo>();
builder.Services.AddScoped<ICartRepo, CartRepo>();
builder.Services.AddScoped<IUserRepo, UserRepo>();
builder.Services.AddScoped<IOrderRepo, OrderRepo>();

//builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();
//builder.Services.AddSession(opt => {
    ////20 minutes
    //opt.IdleTimeout = TimeSpan.FromMinutes(10);
    //opt.Cookie.IsEssential = true;
    //opt.Cookie.HttpOnly = true;
//});



var app = builder.Build();
app.UseStaticFiles();
app.UseSession();



app.MapControllerRoute(name:"Area",pattern:"{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapDefaultControllerRoute();

app.Run();
