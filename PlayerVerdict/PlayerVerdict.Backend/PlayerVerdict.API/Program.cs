using Microsoft.Net.Http.Headers;
using PlayerVerdict.LIB.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


// ---------------------TEMP------------------------------------------ 

const string CorsPolicy = "CorsPolicy";

builder.Services.AddCors(opt => 
{
    opt.AddPolicy(CorsPolicy, policyBuilder =>
    {
                policyBuilder
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
            //.WithOrigins("http://127.0.0.1:5500/PlayerVerdict/PlayerVerdict.Frontend/Fooldal/fooldal.html")
            //.WithHeaders(HeaderNames.ContentType, HeaderNames.Accept)
            //.WithMethods("GET");
    });
});
// ---------------------TEMP------------------------------------------ 



builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// hozzá adja a PlayerVerdictDbContext contextet a Service-hez
builder.Services.AddDbContext<PlayerVerdictDbContext>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(CorsPolicy);

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
