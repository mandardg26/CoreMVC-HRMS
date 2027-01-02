using PulseHrms.Services;
using PulseHrms.Services.Interface;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();



builder.Services.AddScoped<Service>();
builder.Services.AddScoped<IAdminDocName, AdminDocNameService>();
builder.Services.AddScoped<IEmployeeDocName, EmployeeDocNameService>();
builder.Services.AddScoped<IAdminDocument, AdminDocumentService > ();
builder.Services.AddScoped<IEmployeeDocument, EmployeeDocumentService > ();

// Configure Session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseSession();


app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=AuthLogin}/{id?}")
    .WithStaticAssets();


app.Run();
