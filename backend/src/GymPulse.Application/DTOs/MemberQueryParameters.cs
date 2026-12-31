
using System.ComponentModel.DataAnnotations;

namespace GymPulse.Application.DTOs;

public class MemberQueryParameters
{
    [MaxLength(100)]
    public string? Search { get; set; }

    public bool? IsActive { get; set; }

    [RegularExpression(
        "^(firstName|lastName|email|createdAt)$",
        ErrorMessage = "Invalid sorting field.")]
    public string SortBy { get; set; } = "createdAt";

    public bool SortDescending { get; set; } = true;

    [Range(1, 1000000)]
    public int PageNumber { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 10;
}
