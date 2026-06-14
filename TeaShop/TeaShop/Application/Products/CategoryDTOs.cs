using System.ComponentModel.DataAnnotations;
using TeaShop.Application.Validation;

namespace TeaShop.Application.Products;

public sealed record CreateCategoryRequest(
    [Required, MaxLength(100), NoHtml] string Name,
    [MaxLength(500), NoHtml] string? Description);

public sealed record UpdateCategoryRequest(
    [MaxLength(100), NoHtml] string? Name,
    [MaxLength(500), NoHtml] string? Description);

public sealed record CategoryResponse(
    Guid Id,
    string Name,
    string? Description,
    DateTime CreatedAt);
