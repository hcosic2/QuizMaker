using Microsoft.EntityFrameworkCore;
using QuizMaker.Application.Contracts.Interfaces;
using QuizMaker.Application.Quiz.GetQuizzes;
using QuizMaker.Infrastructure.Db.Persistance;
using QuizMaker.Infrastructure.Db.Repositories;
using QuizMaker.Infrastructure.Exporters;
using QuizMaker.Presentation.Api;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<QuizMakerDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssemblyContaining<GetQuizzesQuery>());
builder.Services.AddScoped<IQuizRepository, QuizRepository>();
builder.Services.AddScoped<IQuestionRepository, QuestionRepository>();

builder.Services.AddSingleton<IQuizExporterProvider>(
    _ => new QuizExporterProvider(
        Path.Combine(
            AppContext.BaseDirectory,
            "Exporters")));

var app = builder.Build();
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "QuizMaker API v1");
        options.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
