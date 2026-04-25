namespace EFCore_assignment_2.Entities;

internal class OrganizerProfile
{
    public int Id { get; set; }
    public string Bio { get; set; } = default!;
    public string WebsiteURL { get; set; } = default!;
    public string LogoURL { get; set; } = default!;
    public int OrganizerId { get; set; }
    public Organizer Organizer { get; set; } = default!;
}
