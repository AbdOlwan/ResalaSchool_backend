using At_Seba_School.Services; // لا تنس إضافة هذا الـ using

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// --- استدعاء الـ Extension Methods ---
builder.Services.ConfigureDbContext(builder.Configuration);
builder.Services.ConfigureBusinessServices();
builder.Services.ConfigureMapster();
// ------------------------------------


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();