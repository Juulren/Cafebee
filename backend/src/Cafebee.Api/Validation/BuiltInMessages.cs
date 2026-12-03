using System.ComponentModel.DataAnnotations;
using Cafebee.Api.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;

namespace Cafebee.Api.Validation;

/// <summary>
/// Translated messages for .NET's own validation attributes ([Required], [Range], [StringLength]…).
/// The attributes read these properties every time they validate, so each request gets its own language.
/// Placeholders follow each attribute's format: {0} is the field name, then the attribute's limits.
/// </summary>
public static class BuiltInMessages
{
    public static string Required => Messages.Get("This field is required.");
    public static string Range => Messages.Get("Enter a value from {1} to {2}.");
    public static string RangeAtLeast => Messages.Get("Enter a value of at least {1}.");
    public static string MaxLength => Messages.Get("Use at most {1} characters.");
    public static string LengthBetween => Messages.Get("Use between {2} and {1} characters.");
    public static string Enum => Messages.Get("Choose one of the allowed values.");
    public static string Email => Messages.Get("Enter a valid email address.");
    public static string ChooseCategory => Messages.Get("Choose a category.");
    public static string ChooseMenuItem => Messages.Get("Choose an item from the menu.");

    /// <summary>Errors from reading the request (broken JSON, text where a number goes…).</summary>
    public static void Configure(DefaultModelBindingMessageProvider provider)
    {
        string invalid() => Messages.Get("Enter a valid value.");
        provider.SetMissingRequestBodyRequiredValueAccessor(() => Messages.Get("Send the details in the request body."));
        provider.SetMissingBindRequiredValueAccessor(_ => Required);
        provider.SetMissingKeyOrValueAccessor(() => Required);
        provider.SetValueMustNotBeNullAccessor(_ => Required);
        provider.SetAttemptedValueIsInvalidAccessor((_, _) => invalid());
        provider.SetNonPropertyAttemptedValueIsInvalidAccessor(_ => invalid());
        provider.SetUnknownValueIsInvalidAccessor(_ => invalid());
        provider.SetNonPropertyUnknownValueIsInvalidAccessor(invalid);
        provider.SetValueIsInvalidAccessor(_ => invalid());
        provider.SetValueMustBeANumberAccessor(_ => Messages.Get("Enter a number."));
        provider.SetNonPropertyValueMustBeANumberAccessor(() => Messages.Get("Enter a number."));
    }

    /// <summary>
    /// Runs before a 400 response is built. Parser errors carry no message of their own (MVC would show
    /// "The input was not valid."), so they get a translated one. When the body couldn't be read, the extra
    /// "request: field is required" error only repeats that, so it's dropped.
    /// </summary>
    public static void TidyUnreadableBody(ActionContext context)
    {
        var modelState = context.ModelState;
        var unreadable = false;
        foreach (var (key, entry) in modelState)
        {
            for (var i = 0; i < entry.Errors.Count; i++)
            {
                if (entry.Errors[i] is not { Exception: not null, ErrorMessage: "" }) continue;
                entry.Errors[i] = new ModelError(Messages.Get("Enter a valid value."));
                unreadable = true;
            }
            if (key.StartsWith('$') || key == "") unreadable |= entry.Errors.Count > 0;
        }
        if (!unreadable) return;
        foreach (var parameter in context.ActionDescriptor.Parameters)
            if (parameter.BindingInfo?.BindingSource == BindingSource.Body && modelState.Count > 1)
                modelState.Remove(parameter.Name);
    }
}

/// <summary>Points .NET's validation attributes at <see cref="BuiltInMessages"/> unless they set their own message.</summary>
public class TranslatedValidationMetadataProvider : IValidationMetadataProvider
{
    public void CreateValidationMetadata(ValidationMetadataProviderContext context)
    {
        foreach (var attribute in context.ValidationMetadata.ValidatorMetadata.OfType<ValidationAttribute>())
        {
            if (attribute.ErrorMessage is not null || attribute.ErrorMessageResourceType is not null) continue;
            var name = attribute switch
            {
                RequiredAttribute => nameof(BuiltInMessages.Required),
                RangeAttribute { Maximum: int.MaxValue } => nameof(BuiltInMessages.RangeAtLeast),
                RangeAttribute => nameof(BuiltInMessages.Range),
                StringLengthAttribute { MinimumLength: > 0 } => nameof(BuiltInMessages.LengthBetween),
                StringLengthAttribute => nameof(BuiltInMessages.MaxLength),
                EnumDataTypeAttribute => nameof(BuiltInMessages.Enum),
                EmailAddressAttribute => nameof(BuiltInMessages.Email),
                _ => null,
            };
            if (name is null) continue;
            attribute.ErrorMessageResourceType = typeof(BuiltInMessages);
            attribute.ErrorMessageResourceName = name;
        }
    }
}
