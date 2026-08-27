using Contrato.Data;
using Contrato.Repository;
using Microsoft.EntityFrameworkCore;

namespace Contrato
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddDbContext<ContratoDbContext>( options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("permitirFront", policy =>
                {
                    policy.WithOrigins("http://localhost:5128").AllowAnyHeader().AllowAnyMethod();
                });
            });
            builder.Services.AddScoped<IContratoRepository, ContratoRepository>();
            builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            builder.Services.AddControllers();
            var app = builder.Build();
            app.UseCors("permitirFront");
            app.UseAuthorization();
            app.MapControllers();

            app.MapGet("/", () => "Hello World!");

            app.Run();
        }
    }
}
