using Microsoft.EntityFrameworkCore;
using POS_SYSTEM.Infrastructure.DbContext;
using Microsoft.AspNetCore.Identity;
using POS_SYSTEM.Infrastructure.Identity;

var builder = WebApplication.CreateBuilder(args);

#region DBConnection
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DBCS")));
#endregion

#region Identity
builder.Services.AddIdentity<ApplicationUser,ApplicationRole>().AddEntityFrameworkStores<AppDbContext>().AddDefaultTokenProviders();
#endregion

builder.Services.AddControllers();

builder.Services.AddOpenApi();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
