using BusinessLogic.Services;
using FileRepositories;
using RepositoryContracts;
using WebAPI;
using WebAPI.DummyData;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IPostRepository, PostFileRepository>();
builder.Services.AddScoped<IUserRepository, UserFileRepository>();
builder.Services.AddScoped<ICommentRepository, CommentFileRepository>();

builder.Services.AddScoped<UsersService>();
builder.Services.AddScoped<PostsService>();
builder.Services.AddScoped<CommentsService>();

builder.Services.AddExceptionHandler<BusinessExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

// Dummy data til udvikling. Fjern denne linje og mappen DummyData, når der skiftes til en database.
await DummyDataSeeder.SeedAsync(app.Services, Path.Combine(app.Environment.ContentRootPath, "DummyData", "dummy-data.json"));

app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();