using Chords.Application.CQRS;
using Chords.Application.CQRS.Songs.Commands;
using Chords.Application.CQRS.Songs.Handlers;
using Chords.Application.CQRS.Songs.Queries;
using Chords.Application.DTOs;
using Chords.Application.Interfaces;
using Chords.Infrastructure.Data;
using Chords.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<ChordsDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<ISongRepository, SongRepository>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("frontend", policy =>
        policy.WithOrigins("http://localhost:4200", "https://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

builder.Services.AddScoped<IQueryHandler<GetSongsQuery, IReadOnlyList<SongListItemDto>>, GetSongsQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetSongDetailsQuery, SongDto?>, GetSongDetailsQueryHandler>();
builder.Services.AddScoped<ICommandHandler<CreateSongCommand, int>, CreateSongCommandHandler>();
builder.Services.AddScoped<ICommandHandler<UpdateSongCommand, bool>, UpdateSongCommandHandler>();
builder.Services.AddScoped<ICommandHandler<DeleteSongCommand, bool>, DeleteSongCommandHandler>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("frontend");
app.UseAuthorization();
app.MapControllers();

app.Run();
