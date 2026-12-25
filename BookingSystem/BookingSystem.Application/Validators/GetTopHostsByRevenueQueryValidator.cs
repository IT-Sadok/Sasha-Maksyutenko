using BookingSystem.Application.Features.Statistics.Queries.GetTopHostsByRevenue;
using FluentValidation;

namespace BookingSystem.Application.Validators;

public class GetTopHostsByRevenueQueryValidator : AbstractValidator<GetTopHostsByRevenueQuery>
{
    public GetTopHostsByRevenueQueryValidator()
    {
        RuleFor(x => x.Threshold)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Threshold must be greater than or equal to zero.");
    }
}