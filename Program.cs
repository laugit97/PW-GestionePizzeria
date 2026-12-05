using PWGestionePizzeria.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// Iniezione dipendenze
builder.Services.AddScoped<DbService>();
builder.Services.AddScoped<PizzeService>();
builder.Services.AddScoped<IngredientiService>();
builder.Services.AddScoped<OrdiniService>();
builder.Services.AddScoped<TavoliService>();
builder.Services.AddScoped<RigheOrdineService>();
builder.Services.AddScoped<IngredientiRigaOrdineService>();
builder.Services.AddScoped<OrdineTavoliService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
