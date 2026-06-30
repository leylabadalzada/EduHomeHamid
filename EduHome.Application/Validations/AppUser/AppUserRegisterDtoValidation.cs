using EduHome.DTOS.AppUser;
using FluentValidation;

namespace EduHome.Validations.AppUser
{
    public class AppUserRegisterDtoValidation : AbstractValidator<AppUserRegisterDto>
    {
        public AppUserRegisterDtoValidation()
        {
            RuleFor(a => a.Email)
                .NotEmpty()
                .NotNull()
                .MinimumLength(6)
                .EmailAddress(); //todo: email ve username ucun unique olma qaydasi. 

        }
    }
}
