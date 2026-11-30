using System.ComponentModel.DataAnnotations;

namespace Orders.Api;

/// <summary>
/// JSON body for <c>POST /customers</c>. Annotations run before the handler.
/// A duplicate email is a service result, not a validation error.
/// </summary>
public sealed record CreateCustomerRequest(
    [property: Required(ErrorMessage = "Name is required.")]
    [property: StringLength(80, MinimumLength = 1, ErrorMessage = "Name is required.")]
    string Name,
    [property: Required(ErrorMessage = "Email is required.")]
    [property: EmailAddress(ErrorMessage = "Email is not valid.")]
    [property: StringLength(256, MinimumLength = 1, ErrorMessage = "Email is required.")]
    string Email);
