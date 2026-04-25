namespace EFCore_assignment_2.Entities;

internal class Event
{
    public int Id { get; set; }
    public string Title { get; set; } = default!;
    public string Description { get; set; } = default!;
    public DateTime StartDate { get; set; } = default!;
    public DateTime? EndDate { get; set; } = default!;
    public int MaxAttendees { get; set; }
    public ICollection<Event> Sessions { get; set; } = [];
    public int? PartentEventId { get; set; }
    public Event PartentEvent { get; set; } = default!;
    public int OrganizerId { get; set; }
    public Organizer Organizer { get; set; } = default!;
}
