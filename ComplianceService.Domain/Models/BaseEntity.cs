using System.ComponentModel.DataAnnotations;

namespace ComplianceService.Domain.Models;

public class BaseEntity
{
    [Key]
    public Guid Id { get; set; }
}