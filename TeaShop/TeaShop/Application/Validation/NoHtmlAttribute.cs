using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace TeaShop.Application.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed class NoHtmlAttribute : ValidationAttribute
{
    // Matches HTML tags, named entities (&amp;), decimal (&#123;) and hex (&#x7b;) character references.
    // Compiled + explicit timeout to prevent ReDoS on pathological input.
    private static readonly Regex HtmlPattern = new(
        @"<[^>]*>|&[a-zA-Z]{2,6};|&#[0-9]{1,6};|&#x[0-9a-fA-F]{1,6};",
        RegexOptions.Compiled | RegexOptions.IgnoreCase,
        matchTimeout: TimeSpan.FromMilliseconds(100));

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not string str || string.IsNullOrEmpty(str))
            return ValidationResult.Success;

        try
        {
            if (HtmlPattern.IsMatch(str))
                return new ValidationResult($"The field {validationContext.DisplayName} must not contain HTML.");
        }
        catch (RegexMatchTimeoutException)
        {
            return new ValidationResult($"The field {validationContext.DisplayName} contains invalid content.");
        }

        return ValidationResult.Success;
    }
}
