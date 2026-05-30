Environment.SetEnvironmentVariable(
    "GOOGLE_APPLICATION_CREDENTIALS",
    @"D:\Sahil\Chatzen\31-3-26\ChatbotDialogFlow\ChatbotDialogFlow\chatpro-yoda-dad0654a5846.json"
);

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddSingleton<DialogflowService>();
builder.Services.AddSingleton<KnowledgeService>();
builder.Services.AddControllersWithViews();

var app = builder.Build();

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
