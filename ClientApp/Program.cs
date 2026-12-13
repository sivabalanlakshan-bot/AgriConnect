var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:5300");

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.Run();
