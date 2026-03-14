

using NetflixClone.Application.UseCases.Movies.RecommendMoviesForUser;
using NetflixClone.Application.UseCases.Ratings.AddRating;
using NetflixClone.Application.UseCases.Movies.GetAllMovies;
using NetflixClone.Application.UseCases.Movies.GetMovieById;

using NetflixClone.Domain.Interfaces;
using NetflixClone.Domain.Services;
using NetflixClone.Infrastructure.Repositories;
using NetflixClone.Infrastructure.Persistence.Context;
using NetflixClone.Infrastructure.Recommendation;
using Microsoft.EntityFrameworkCore;




namespace NetflixClone
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // DbContext
            builder.Services.AddDbContext<RecommendationDbContext>(options =>
            {
                options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));


            });

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowReactLocalhost", policy =>
                {
                    policy
                         .WithOrigins(
                "http://localhost:8080",
                "https://localhost:8080",
                "http://localhost:5173",
                "https://localhost:5173"
            )
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                });
            });
            // Repositories
            builder.Services.AddScoped<IMovieRepository, MovieRepository>();
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IRatingRepository, RatingRepository>();

            // Machine Learning model (singleton)
            builder.Services.AddSingleton<IRecommendationModel, MachineLearningModel>();

            // Recommendation policy
            builder.Services.AddScoped<RecommendationPolicy>();

            // Application handlers
            builder.Services.AddScoped<AddRatingHandler>();
            builder.Services.AddScoped<GetMovieByIdHandler>();
            builder.Services.AddScoped<GetAllMoviesHandler>();
            builder.Services.AddScoped<RecommendMoviesHandler>();


            var app = builder.Build();

          

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseCors("AllowReactLocalhost");


            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
