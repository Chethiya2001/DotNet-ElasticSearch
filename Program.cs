using SearchWithelasticSearch.Configs;
using SearchWithelasticSearch.Service;

var builder = WebApplication.CreateBuilder(args);


builder.Services.Configure<ElasticSettings>(builder.Configuration.GetSection("ElasticSettings"));

// Add services to the container.
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();


builder.Services.AddSingleton<IElasticService, ElasticService>();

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
