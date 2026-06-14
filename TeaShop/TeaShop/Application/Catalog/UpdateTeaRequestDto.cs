using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TeaShop.Application.Validation;

namespace TeaShop.Application.Catalog;

public sealed record UpdateTeaRequestDto(
    [Required, MinLength(1), MaxLength(100), NoHtml] string Name,
    [property: JsonRequired][Range(0.01, 10_000)] decimal Price,
    [property: JsonRequired][Range(0, 10_000)] int Stock,
    [property: JsonRequired] Guid CategoryId
);
