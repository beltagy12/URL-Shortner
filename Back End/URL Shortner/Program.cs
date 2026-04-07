var builder = WebApplication.CreateBuilder(args);

// 1. أضف خدمات الـ CORS وتأكد إنها قبل الـ Build
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder =>
        {
            builder.AllowAnyOrigin()    // يسمح بطلبات من أي مكان (زي ملف الـ HTML بتاعك)
                   .AllowAnyMethod()    // يسمح بـ GET, POST, إلخ
                   .AllowAnyHeader();   // يسمح بأي Header زي Content-Type
        });
});

builder.Services.AddControllers();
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

// 2. تفعيل الـ CORS (لازم يكون قبل الـ Authorization والـ Controllers)
app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();