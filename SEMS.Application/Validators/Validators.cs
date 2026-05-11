using FluentValidation;
using SEMS.Application.DTOs;

namespace SEMS.Application.Validators;

public sealed class RegisterStudentRequestValidator : AbstractValidator<RegisterStudentRequest>
{
    public RegisterStudentRequestValidator()
    {
        RuleFor(x => x.StudentNumber).NotEmpty().MaximumLength(30);
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(80);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(80);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).MinimumLength(8).Matches("[A-Z]").WithMessage("Password must contain an uppercase letter.");
        RuleFor(x => x.ConfirmPassword).Equal(x => x.Password);
    }
}

public sealed class SubmitPaymentRequestValidator : AbstractValidator<SubmitPaymentRequest>
{
    public SubmitPaymentRequestValidator()
    {
        RuleFor(x => x.StudentId).NotEmpty();
        RuleFor(x => x.AmountPaid).GreaterThan(0);
        RuleFor(x => x.TransactionDate).LessThanOrEqualTo(DateTime.Today.AddDays(1));
        RuleFor(x => x.ProofFilePath).NotEmpty();
    }
}

public sealed class ConfirmEnrollmentRequestValidator : AbstractValidator<ConfirmEnrollmentRequest>
{
    public ConfirmEnrollmentRequestValidator()
    {
        RuleFor(x => x.StudentId).NotEmpty();
        RuleFor(x => x.AcademicYear).NotEmpty();
        RuleFor(x => x.SubjectIds).NotEmpty().WithMessage("Select at least one subject.");
    }
}
