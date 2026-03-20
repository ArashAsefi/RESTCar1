using System.Text;
using RESTCar1.Models;

namespace RESTCar1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            //_____tilføjer listen
          builder.Services.AddSingleton<CarRepoList>(new CarRepoList(true));
          builder.Services.AddOpenApi();
            // Add services to the container.


            builder.Services.AddControllers();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy(name: "AllowAll",
                                          policy =>
                                          {
                                              policy.AllowAnyOrigin().
                                              AllowAnyMethod().
                                              AllowAnyHeader();
                                          });
            });
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();




            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
           // builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            //if (app.Environment.IsDevelopment())
            //{
            //    app.MapOpenApi();
            //}

            //__ cors med swagger
            app.UseSwagger();
            app.UseSwaggerUI();
            //__brug af cors

            app.UseCors("AllowAll"); // så den kan blive brugt 

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
