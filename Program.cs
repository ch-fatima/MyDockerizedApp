var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors();  

app.UseHttpsRedirection();
app.UseAuthorization();

var products = new List<string> { "لپ تاپ", "موبایل", "کتاب", "لوازم جانبی موبایل" };

app.MapGet("/products", () => products);
app.MapPost("/products", (string newProduct) =>
{
    products.Add(newProduct);
    return Results.Ok(newProduct);
});

app.MapControllers();
app.Run();