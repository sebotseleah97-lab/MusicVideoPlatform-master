using Application.DTOs;
using FluentValidation;

namespace Application.Validators
{
    public class CreateArtistDtoValidator : AbstractValidator<CreateArtistDto>
    {
        public CreateArtistDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MinimumLength(2).MaximumLength(100);
            RuleFor(x => x.Bio).MaximumLength(2000);
        }
    }
}
