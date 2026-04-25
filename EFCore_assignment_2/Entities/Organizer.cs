namespace EFCore_assignment_2.Entities;

internal class Organizer
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string CompanyName { get; set; } = default!;
    public bool IsVerified { get; set; } = default!;
    public OrganizerProfile Profile { get; set; } = default!;
}
