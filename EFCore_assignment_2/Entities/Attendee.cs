using System.ComponentModel.DataAnnotations;

namespace EFCore_assignment_2.Entities;

internal class Attendee
{
    public int Id { get; set; }
    public string FullName { get; set; } = default!;
    
    [EmailAddress]
    public string EmailAddress { get; set; } = default!;
    public Address HomeAddress { get; set; } = default!;
    public Badge Badge { get; set; } = default!;
}
