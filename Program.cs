const string appVersion = "1.0";

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Authentication service
builder.Services.AddAuthentication("Cookies") 
	.AddCookie("Cookies", options => { options.LoginPath = "/Account/Login"; }); 

// Site options service
builder.Services.Configure<SiteOptions>(
	builder.Configuration.GetSection("SiteOptions"));

// Logging service
builder.Logging.ClearProviders(); 
builder.Logging.AddProvider( new FileLoggerProvider($"logs/app-{DateTime.Today:MM-dd-yy}.log"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// Custom logging middleware
app.UseMiddleware<RequestLogMiddleware>();

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Configure API endpoints
app.MapGet("/api/notes", () => Results.Ok(NoteManager.GetNotes()));
app.MapGet("/health", () => Results.Ok(new { status = "Healthy", version = appVersion, }));

app.Run();
