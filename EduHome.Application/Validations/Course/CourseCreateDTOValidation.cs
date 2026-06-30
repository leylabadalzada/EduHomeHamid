using EduHome.DTOS.Course;
using FluentValidation;

namespace EduHome.Validations.Course
{
    public class CourseCreateDTOValidation : AbstractValidator<CourseCreatDTO>
    {
        public CourseCreateDTOValidation()
        {
            RuleFor(r=>r.Info).NotNull().NotEmpty().MinimumLength(3);
            RuleFor(r=>r.Desc).NotNull().NotEmpty().MinimumLength(3);
            RuleFor(r=>r.Info).NotNull().NotEmpty().MinimumLength(3);
            RuleFor(r=>r.Title).NotNull().NotEmpty().MinimumLength(3);
            RuleFor(r => r.CategoryID).NotEqual(Guid.Empty);
            RuleFor(r => r.Price).GreaterThanOrEqualTo(0);
        }
    }
}
