using System;
using System.Collections.Generic;
using System.Text;

namespace Nexora.Identity.Application.Common.Configuration;

public sealed record IdentityEmailPolicy
{
    public TimeSpan VerificationLifetime { get; }
    public TimeSpan OtpLoginLifetime { get; }
    public TimeSpan PasswordResetLifetime { get; }
    public TimeSpan EmailChangeLifetime { get; }

    public IdentityEmailPolicy(
        TimeSpan verificationLifetime,
        TimeSpan otpLoginLifetime,
        TimeSpan passwordResetLifetime,
        TimeSpan emailChangeLifetime)
    {
        if (verificationLifetime <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(
                nameof(verificationLifetime));

        if (otpLoginLifetime <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(
                nameof(otpLoginLifetime));

        if (passwordResetLifetime <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(
                nameof(passwordResetLifetime));

        if (emailChangeLifetime <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(
                nameof(emailChangeLifetime));

        VerificationLifetime = verificationLifetime;
        OtpLoginLifetime = otpLoginLifetime;
        PasswordResetLifetime = passwordResetLifetime;
        EmailChangeLifetime = emailChangeLifetime;
    }
}