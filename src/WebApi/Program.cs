// Program.cs neden sadece WebApi'de? Çünkü o, hem giriş noktası hem de composition root — yani tüm parçaların (DI, middleware, config) birbirine
// bağlandığı ve uygulamanın başladığı yer. Kütüphaneler yetenek sağlar; host (WebApi) onları birleştirip çalıştırır. Clean Architecture'da en
// dıştaki katman budur, o yüzden herkesi (Application + Infrastructure) o referans eder.

using EShop.Application.Categories;
using EShop.Application.Products;
using EShop.Infrastructure;
using EShop.WebApi;
using FluentValidation;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddScoped<GetCategoriesQueryHandler>();
builder.Services.AddScoped<CreateCategoryCommandHandler>();
builder.Services.AddScoped<GetCategoriesWithProductsNaiveQueryHandler>();
builder.Services.AddScoped<GetCategoriesWithProductsHandler>();
builder.Services.AddScoped<CategorySummaryHandler>();
builder.Services.AddScoped<IValidator<CreateCategoryCommand>, CreateCategoryCommandValidator>();

builder.Services.AddScoped<GetProductsQueryHandler>();
builder.Services.AddScoped<GetProductsPagedQueryHandler>();

builder.Services.AddControllers();
builder.Services.AddExceptionHandler<ValidationExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
  app.UseSwagger();
  app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
