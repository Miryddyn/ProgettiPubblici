
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using ProgettoOfficina.Context;
using ProgettoOfficina.Repositories;
using ProgettoOfficina.Services;
using System.Text;
using ProgettoOfficina.Models;

namespace ProgettoOfficina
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

            #region leggere i paramietri da appsettings.json o da variabili d'ambiente
            string sIssuer = "";
            string sAudience = "";
            string sSecret = "";
            int iDebug = -1;
            string sConnectionString = "";
            try
            {
                iDebug = Convert.ToInt32(builder.Configuration.GetSection("Parametri").GetSection("Debug").Value);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Errore durante la lettura del parametro Debug: {ex.Message}");
                //per default se non riesco a leggere il parametro da appsettings.json allora sono in sviluppo
                iDebug = 0;
            }

            sSecret = builder.Configuration.GetSection("Parametri").GetSection("JWT").GetSection("secret").Value;
            Environment.SetEnvironmentVariable("JWT_SECRET", sSecret);

            Funzioni funzioni = new Funzioni();
            if (iDebug == 0)
            {
                sIssuer = builder.Configuration.GetSection("Parametri").GetSection("JWT").GetSection("issuer_prod").Value;
                sAudience = builder.Configuration.GetSection("Parametri").GetSection("JWT").GetSection("audience_prod").Value;
                sConnectionString = funzioni.FncStrDecrypt(builder.Configuration.GetConnectionString("DatabaseProd"), sSecret);
            }
            else
            {
                sIssuer = builder.Configuration.GetSection("Parametri").GetSection("JWT").GetSection("issuer_svil").Value;
                sAudience = builder.Configuration.GetSection("Parametri").GetSection("JWT").GetSection("audience_svil").Value;
                sConnectionString = funzioni.FncStrDecrypt(builder.Configuration.GetConnectionString("DatabaseTest"), sSecret);
            }

            Environment.SetEnvironmentVariable("JWT_ISSUER", sIssuer);
            Environment.SetEnvironmentVariable("JWT_AUDIENCE", sAudience);
            Environment.SetEnvironmentVariable("JWT_DEBUG", iDebug.ToString());
            Environment.SetEnvironmentVariable("CONNECTION_STRING", sConnectionString);
            #endregion


            builder.Services.AddAuthentication().AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = sIssuer,
                    ValidAudience = sAudience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(sSecret))
                };
            });


            #region Configurazione delle iniezioni
            builder.Services.AddDbContext<OfficinaContext>(options => options.UseSqlServer(sConnectionString));

            //singeltonizzazione dei repository o servizio, in questo modo viene creata una sola istanza di ogni repository per tutta l'applicazione, evitando di creare più connessioni al database
            //builder.Services.AddSingleton<InterventoRepo>();
            //builder.Services.AddSingleton<InterventoService>();

            //adscoped, in questo modo viene creata una nuova istanza di ogni repository e di ogni servizio per ogni richiesta, evitando di condividere le stesse istanze tra le richieste
            builder.Services.AddScoped<ClienteRepo>();
            builder.Services.AddScoped<InterventoRepo>();
            builder.Services.AddScoped<ClienteService>();
            builder.Services.AddScoped<InterventoService>();

            //adtransient, in questo modo viene creata una nuova istanza di ogni repository e di ogni servizio ogni volta che viene richiesta, evitando di condividere le stesse istanze tra le richieste e permettendo di avere più istanze per ogni richiesta
            //builder.Services.AddTransient<ClienteRepo>();
            //builder.Services.AddTransient<InterventoRepo>();
            //builder.Services.AddTransient<ClienteService>();
            //builder.Services.AddTransient<InterventoService>();
            #endregion

            #region Configurazione di dev per CORS
            //#if DEBUG
            // 1. Definisci la policy CORS
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowArubaSite", policy =>
                {
                    // Sostituisci con l'URL esatto del tuo sito Aruba
                    policy.WithOrigins("https://localhost")
                          .AllowAnyMethod()
                          .AllowAnyHeader()
                          .SetIsOriginAllowedToAllowWildcardSubdomains(); // Utile se usi sottodomini
                });
            });
            //#endif

            var app = builder.Build();

            // CONFIGURAZIONE PIPELINE E ORDINE DEI MIDDLEWARE (Cruciale!).
            // Il CORS deve essere SEMPRE uno dei primissimi middleware, prima di redirect e rotte
            app.UseCors("AllowArubaSite");

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            
            app.UseHttpsRedirection();
            #endregion
            
            app.UseAuthentication();
            app.UseAuthorization();
            
            app.MapControllers();
            
            app.Run();

        }
    }
}
