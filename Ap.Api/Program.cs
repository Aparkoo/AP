using Ap.Infrastructure.Extensions;


var builder = WebApplication.CreateBuilder(args);

// اضافه کردن سرویس‌های Infrastructure
builder.Services.AddDatabaseServices(builder.Configuration);

// سایر سرویس‌ها
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// پیکربندی pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();