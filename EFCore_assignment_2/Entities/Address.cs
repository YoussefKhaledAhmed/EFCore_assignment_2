using Microsoft.EntityFrameworkCore;

namespace EFCore_assignment_2.Entities;

[Owned]
internal class Address
{
    public string Street { get; set; } = default!;
    public string City { get; set; } = default!;
    public string Country { get; set; } = default!;
    public int PostalCode { get; set; }
}
