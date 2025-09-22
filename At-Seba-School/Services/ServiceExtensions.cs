using BLL.Mappers;
using BLL.Services.Implementaion;
using BLL.Services.Implementaion.UserService;
using BLL.Services.Interfaces;
using BLL.Services.Interfaces.UserServic;
using DAL.Context;
using DAL.Repositories.Implementations.Exercieses;
using DAL.Repositories.Implementations.Headers;
using DAL.Repositories.Implementations.LessonsRepo;
using DAL.Repositories.Implementations.Public;
using DAL.Repositories.Implementations.UsersRepo;
using DAL.Repositories.Interfaces.Exercieses;
using DAL.Repositories.Interfaces.Headers;
using DAL.Repositories.Interfaces.LessonRepo;
using DAL.Repositories.Interfaces.Public;
using DAL.Repositories.Interfaces.UsersRepo;
using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace At_Seba_School.Services
{
    public static class ServiceExtensions
    {
        public static IServiceCollection ConfigureBusinessServices(this IServiceCollection services)
        {

            #region AddScoped Repositories
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IUnitRepository, UnitRepository>();
            services.AddScoped<IPhaseRepository, PhaseRepository>();
            services.AddScoped<IGradeRepository, GradeRepository>();
            services.AddScoped<ITermRepository, TermRepository>();
            services.AddScoped<ICourseRepository, CourseRepository>();
            services.AddScoped<ILessonRepository, LessonRepository>();
            services.AddScoped<IExerciseRepository, ExerciseRepository>();
            services.AddScoped<IExerciseOptionRepository, ExerciseOptionRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IUserProgressRepository, UserProgressRepository>();
            // --- الإضافات الجديدة ---
            services.AddScoped<ILessonContentRepository, LessonContentRepository>();
            services.AddScoped<IMatchingOptionRepository, MatchingOptionRepository>();
            services.AddScoped<IBadgeRepository, BadgeRepository>();
            services.AddScoped<IUserBadgeRepository, UserBadgeRepository>();
            services.AddScoped<IUserExerciseAttemptRepository, UserExerciseAttemptRepository>();



            #endregion


            #region AddScoped Services
            services.AddScoped<IExerciseService, ExerciseService>();
            services.AddScoped<IEducationalContentService, EducationalContentService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IGamificationService, GamificationService>();
            services.AddScoped<IUserProgressService, UserProgressService>();

            #endregion
            return services;
        }

        public static IServiceCollection ConfigureDbContext(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            return services;
        }

        public static IServiceCollection ConfigureMapster(this IServiceCollection services)
        {
            // تنظيم إعدادات Mapster
            MappingConfig.RegisterMaps(services);

            // تسجيل Mapper كخدمة Singleton
            var config = TypeAdapterConfig.GlobalSettings;
            services.AddSingleton(config);
            services.AddScoped<IMapper, ServiceMapper>();

            return services;
        }
    }
}
