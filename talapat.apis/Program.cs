
using System;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
using talabatDomain.core.interfase;
using talabatDomain.core.models;
using talabatDomain.core.models.identity;
using talabatDomain.core.services;
using talapat.apis.Erors;
using talapat.apis.Extension;
using talapat.apis.hellpers;
using talapat.apis.Meddelwares;
using talapat.Reposatory;
using talapat.Reposatory.Data;
using talapat.Reposatory.identity;
using talapat.services;

namespace talapat.apis

{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<Dpcontextt>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            builder.Services.AddDbContext<appidentitydpContext>(option =>
            {
                option.UseSqlServer(builder.Configuration.GetConnectionString("IdentityConnection"));
            });
            builder.Services.AddSingleton<IConnectionMultiplexer>(options=>
            {
                var connection = builder.Configuration.GetConnectionString("RedisConnection");
                return ConnectionMultiplexer.Connect(connection);
            }
            );
            
            builder.Services.AddApplicationservices(); // m3mol class  3shan ashyl kol services aly3mltaha 

            builder.Services.AddIdentity<appuser, IdentityRole>()
                .AddEntityFrameworkStores<appidentitydpContext>();
            builder.Services.AddScoped<ItokenServices, tokeenservicess>();
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
            {
             options.TokenValidationParameters = new TokenValidationParameters
             {
                 ValidateIssuer = true,
                 ValidIssuer = builder.Configuration["JWT:ValidIssuer"],

                 ValidateAudience = true,
                 ValidAudience = builder.Configuration["JWT:ValidAudience"],

                 ValidateLifetime = true,

                 ValidateIssuerSigningKey = true,
                 IssuerSigningKey = new SymmetricSecurityKey(
                     Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"])
                 )
                };
             });



            var app = builder.Build();

            //update data base 

            //Dpcontextt dpcontex = new Dpcontextt();
            //await dpcontex.Database.MigrateAsync(); //invalid 
            using  var scop  = app.Services.CreateScope(); //group of services life time scoped 
            var services = scop.ServiceProvider;//services it self
           var logerfacotry = services.GetRequiredService<ILoggerFactory>(); ////loger show exption in consol  
            try
            {
                var dpcontext = services.GetRequiredService<Dpcontextt>(); // ask clr to create opbject  explicitly  
                await dpcontext.Database.MigrateAsync();//update database
                var identitydpcontext= services.GetRequiredService<appidentitydpContext>();
                await identitydpcontext.Database.MigrateAsync();//update databbase

                var usermanger = services.GetRequiredService<UserManager<appuser>>();
                await appidentityseed.seeduserasync(usermanger);
                //add dataseeding 
               await storedataseeds.seedasync(dpcontext);
                //scop.Dispose();
            }
            catch (Exception ex) { 
                var loger= logerfacotry.CreateLogger<Program>();
                loger.LogError(ex, "eror on event aplay database migrations");
            }

         
           
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseMiddleware<ExptionMeddelwar>();
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseStaticFiles();
            app.UseStatusCodePagesWithRedirects("/error/{0}");
            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
