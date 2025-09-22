using DAL.Entities;
using Mapster;
using Microsoft.Extensions.DependencyInjection;
using Shared_Layer.DTOs;

namespace BLL.Mappers
{
    public static class MappingConfig
    {
        public static void RegisterMaps(this IServiceCollection services)
        {
            // ## Basic Entity -> Dto mappings ##
            // These are simple one-to-one mappings for entities that don't need custom logic.
            TypeAdapterConfig<Phase, PhaseDto>.NewConfig();
            TypeAdapterConfig<Grade, GradeDto>.NewConfig();
            TypeAdapterConfig<Term, TermDto>.NewConfig();
            TypeAdapterConfig<Unit, UnitDto>.NewConfig();
            TypeAdapterConfig<ExerciseOption, ExerciseOptionDto>.NewConfig();
            TypeAdapterConfig<Badge, BadgeDto>.NewConfig(); // Basic mapping for Badge details

            // ## Custom Mappings ##

            // Course -> CourseDto: Include names from related entities.
            TypeAdapterConfig<Course, CourseDto>
                .NewConfig()
                .Map(dest => dest.GradeName, src => src.Grade.Name) // Assumes Navigation Property "Grade" exists
                .Map(dest => dest.TermName, src => src.Term.Name);   // Assumes Navigation Property "Term" exists

            // Lesson -> LessonDto: Calculate the number of exercises.
            // Note: UserScore is intentionally not mapped here. It's user-specific and should be
            // populated in the service layer after the initial mapping.
            TypeAdapterConfig<Lesson, LessonDto>
                .NewConfig()
                .Map(dest => dest.ExerciseCount, src => src.Exercises.Count); // Assumes Navigation Property "Exercises" exists

            TypeAdapterConfig<LessonContent, LessonContentDto>
               .NewConfig()
               .Map(dest => dest.Type, src => src.Type.ToString()); // Convert enum to string

            // ## Lesson Detail Mapping ##
            // تحديث المابينج الخاص بالدرس ليشمل المحتوى
            TypeAdapterConfig<Lesson, LessonDetailDto>
                .NewConfig()
                .Map(dest => dest.ExerciseCount, src => src.Exercises.Count)
                // Contents و Exercises سيتم تحويلهما تلقائياً بناءً على القواعد الأخرى
                .Map(dest => dest.Contents, src => src.Contents.OrderBy(c => c.Order)) // Ensure content is ordered
                .Map(dest => dest.Exercises, src => src.Exercises.OrderBy(e => e.Order)); // Ensure exercises are ordered
        

        // Exercise -> ExerciseDto: Convert the ExerciseType enum to its string representation.
        TypeAdapterConfig<Exercise, ExerciseDto>
                .NewConfig()
                .Map(dest => dest.Type, src => src.Type.ToString());

            // User -> UserDto: Map user details including their earned badges.
            TypeAdapterConfig<User, UserDto>
                .NewConfig()
                // TotalPoints is assumed to be a property on the User entity.
                // It will be mapped automatically by convention if the names match.
                // We are explicitly mapping the collection of badges.
                .Map(dest => dest.EarnedBadges, src => src.UserBadges); // Assumes Navigation Property "UserBadges" exists



            TypeAdapterConfig<UserProgress, UserProgressDto>
              .NewConfig()
              .Map(dest => dest.LessonTitle, src => src.Lesson.Title); // Assumes "Lesson" navigation property is loaded




            // UserBadge -> BadgeDto: This is a crucial mapping for the above User->UserDto map.
            // It transforms the join entity (UserBadge) into the desired DTO (BadgeDto).
            TypeAdapterConfig<UserBadge, BadgeDto>
                .NewConfig()
                .Map(dest => dest.Name, src => src.Badge.Name)             // Get Name from the nested Badge entity
                .Map(dest => dest.Description, src => src.Badge.Description) // Get Description from the nested Badge entity
                .Map(dest => dest.ImageUrl, src => src.Badge.ImageUrl)       // Get ImageUrl from the nested Badge entity
                .Map(dest => dest.DateEarned, src => src.DateEarned);        // Get DateEarned from the UserBadge entity itself
        }
    }
}