using CvAnalysis.Services;
using CvAnalysisApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Servislerimizi sisteme tanýtýyoruz. Bu satýrlar builder.Build() iþleminden ÖNCE olmalýdýr!
builder.Services.AddScoped<PdfReaderService>();
builder.Services.AddScoped<WordReaderService>();

// Yapay zeka servisimiz HttpClient kullanacaðý için onu bu þekilde ekliyoruz
builder.Services.AddHttpClient<GeminiApiService>();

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
