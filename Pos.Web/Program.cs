using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Pos.Core.Shared;
using Pos.Infrastructure.MessageBus;
using Pos.Infrastructure.Persistence;
using Pos.Web.Api;
using Pos.Web.Data;
using Pos.Web.Features.Authentication.Adapter;
using Pos.Web.Features.Authentication.Flow;
using Pos.Web.Features.Authentication.Port;
using Pos.Web.Features.ProductCatalog.Adapter;
using Pos.Web.Features.ProductCatalog.Flow;
using Pos.Web.Features.ProductCatalog.Port;
using Pos.Web.Features.StockManagement.Adapter;
using Pos.Web.Features.StockManagement.Flow;
using Pos.Web.Features.StockManagement.Port;
using Pos.Web.Features.PointOfSale.Adapter;
using Pos.Web.Features.PointOfSale.Flow;
using Pos.Web.Features.PointOfSale.Port;
using Pos.Web.Features.TransactionHistory.Adapter;
using Pos.Web.Features.TransactionHistory.Flow;
using Pos.Web.Features.TransactionHistory.Port;
using Pos.Web;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<PosDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSingleton<IMessageBus, InProcessMessageBus>();

builder.Services.AddScoped<IUserRepository, EfUserRepository>();
builder.Services.AddScoped<IPasswordHasher, BCryptPasswordHasher>();
builder.Services.AddScoped<LoginHandler>();

builder.Services.AddScoped<IProductRepository, EfProductRepository>();
builder.Services.AddScoped<ICategoryRepository, EfCategoryRepository>();
builder.Services.AddScoped<CreateProductHandler>();
builder.Services.AddScoped<UpdateProductHandler>();
builder.Services.AddScoped<GetProductsHandler>();

builder.Services.AddScoped<IStockRepository, EfStockRepository>();
builder.Services.AddScoped<IStockMovementRepository, EfStockMovementRepository>();
builder.Services.AddScoped<AdjustStockHandler>();
builder.Services.AddScoped<GetStockHandler>();
builder.Services.AddScoped<GetStockHistoryHandler>();

builder.Services.AddScoped<ITransactionRepository, EfTransactionRepository>();
builder.Services.AddScoped<IPaymentProcessor, CashPaymentProcessor>();
builder.Services.AddScoped<CreateTransactionHandler>();
builder.Services.AddScoped<AddToCartHandler>();
builder.Services.AddScoped<RemoveFromCartHandler>();
builder.Services.AddScoped<GetCartHandler>();
builder.Services.AddScoped<CompleteTransactionHandler>();

builder.Services.AddScoped<ITransactionRecordRepository, EfTransactionRecordRepository>();
builder.Services.AddScoped<IReportGenerator, JsonReportGenerator>();
builder.Services.AddScoped<GetTransactionsHandler>();
builder.Services.AddScoped<GetTransactionDetailHandler>();
builder.Services.AddScoped<GetDailyReportHandler>();
builder.Services.AddTransient<IEventHandler<TransactionCompletedEvent>, HandleTransactionCompleted>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login";
        options.LogoutPath = "/Logout";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

builder.Services.AddAuthorization();

builder.Services.AddRazorPages();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.MapAuthApi();
app.MapProductApi();
app.MapStockApi();
app.MapTransactionApi();
app.MapReportApi();

app.Services.Initialize();

app.Run();
