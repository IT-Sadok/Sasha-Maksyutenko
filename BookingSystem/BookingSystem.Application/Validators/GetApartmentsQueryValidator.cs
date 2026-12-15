

using BookingSystem.Application.Features.Apartments.Queries.GetApartments;
using FluentValidation;

namespace BookingSystem.Application.Validators;

public class GetApartmentsQueryValidator:AbstractValidator<GetApartmentsQuery>
{
    public GetApartmentsQueryValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100);

        RuleFor(x => x.Start)
            .NotNull()
            .When(x => x.End.HasValue)
            .WithMessage("Start date is required.");

        RuleFor(x => x.End)
            .NotNull()
            .When(x => x.Start.HasValue)
            .WithMessage("End date is required.");
    }
}
