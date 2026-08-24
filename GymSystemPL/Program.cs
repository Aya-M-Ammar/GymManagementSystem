using GymSystemBLL.Mapping;
using GymSystemBLL.BusinessServices.Implementation;
using GymSystemBLL.BusinessServices.Interfaces;
using GymSystemDAL.Data.Contexts;
using GymSystemDAL.Data.SeedData;
using GymSystemDAL.Repositories.Implementation;
using GymSystemDAL.Repositories.Interfaces;
using GymSystemDAL.UnitOfWorkPattern;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
#region Add Services
#region AddService DbContext (DI)
builder.Services.AddDbContext<GymDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

#endregion
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped(typeof(IUnitOfWork), typeof(UnitOfWork));
builder.Services.AddScoped(typeof(ISessionRepository), typeof(SessionRepository));
builder.Services.AddScoped(typeof(IBookingRepository), typeof(BookingRepository));
builder.Services.AddScoped(typeof(IMembershipRepository), typeof(MembershipRepository));

builder.Services.AddAutoMapper(X => X.AddProfile(new MappingProfile()));

builder.Services.AddScoped<IAnaltyicService, AnaltyicService>();
builder.Services.AddScoped<IMemberService, MemberService>();
builder.Services.AddScoped<IPlanService, PlanService>();
builder.Services.AddScoped<ISessionService, SessionService>();
builder.Services.AddScoped<IBookingService, BookingService>();

builder.Services.AddScoped<ITrainerService, TrainerService>();
builder.Services.AddScoped<IMembershipService, MembershipService>(); 
#endregion

var app = builder.Build();

using var scope = app.Services.CreateScope();

var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();


var pendingMigrations = dbContext.Database.GetPendingMigrations();

if (pendingMigrations?.Any() ?? false)
    dbContext.Database.Migrate();


GymDbContextSeeding.SeedData(dbContext);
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
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
