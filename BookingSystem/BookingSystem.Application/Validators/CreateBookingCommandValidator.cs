using BookingSystem.Application.Features.Bookings.Commands.CreateBooking;
using FluentValidation;

namespace BookingSystem.Application.Validators;

public class CreateBookingCommandValidator : AbstractValidator<CreateBookingCommand>
{
    public CreateBookingCommandValidator()
    {
        RuleFor(x => x.ApartmentId)
            .NotEmpty().WithMessage("ApartmentId is required.");
        RuleFor(x => x.StartDate)
            .NotEmpty().WithMessage("StartDate is required.")
            .GreaterThan(DateTime.UtcNow).WithMessage("StartDate must be in the future.")
            .LessThan(x => x.EndDate).WithMessage("StartDate must be before EndDate.");
        RuleFor(x => x.EndDate)
            .NotEmpty().WithMessage("EndDate is required.")
            .GreaterThan(x => x.StartDate).WithMessage("EndDate must be after StartDate.");
    }
}
