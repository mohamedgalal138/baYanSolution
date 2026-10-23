using baYan.Application.Common.Interfaces;
using baYan.Data.BackgroundJobs;
using baYan.Data.BaseRepository;
using baYan.Data.Data;
using baYan.Data.Services;
using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using Hangfire;
using Hangfire.MySql;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure.Internal;


namespace baYan.Data.DependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services,IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DafultConnectionStrings");

            services.AddDbContext<AppDbContext>(options =>
               options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString),

            b => b.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)))
                .AddIdentityCore<AppUser>(options =>
                {
                    options.Password.RequireDigit = false;
                    options.Password.RequiredLength = 6;
                    options.Password.RequireNonAlphanumeric = false;
                    options.Password.RequireUppercase = false;
                    options.Password.RequireLowercase = false;
                }).AddRoles<IdentityRole>()
                .AddUserManager<UserManager<AppUser>>()
                .AddSignInManager<SignInManager<AppUser>>()
                .AddRoleManager<RoleManager<IdentityRole>>()
                .AddEntityFrameworkStores<AppDbContext>();

            services.AddAuthentication(c =>
            {

                c.DefaultScheme = IdentityConstants.ApplicationScheme;
                c.DefaultSignInScheme = IdentityConstants.ExternalScheme;
            }).AddIdentityCookies();

            services.AddHangfire(h =>
            {
                h.SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UseStorage(new MySqlStorage(
                    connectionString,
                    new MySqlStorageOptions
                    {
                        TablesPrefix = "Hangfire_",
                        PrepareSchemaIfNecessary = true,
                        QueuePollInterval = TimeSpan.FromSeconds(5)
                    }

                ));


            });

            services.AddHangfireServer(h =>
            {
                h.WorkerCount = Environment.ProcessorCount * 5;
            });



            services.AddDistributedMemoryCache();

            services.AddScoped<IEventStoreService, EventStoreService>();

            services.AddScoped<IBackgroundEventPublisher, HangfireEventPublisher>();
            services.AddTransient<HangfireMediatorBridge>();

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            
            services.AddScoped(typeof(IPagenationService<>) , typeof(PagenationService<>));
            services.AddScoped<IProductServices, ProductServices>();

            services.AddScoped<IUserServices, UserService>();
            services.AddScoped<ICacheService, CacheService>();

            return services;
        }


    }
}
