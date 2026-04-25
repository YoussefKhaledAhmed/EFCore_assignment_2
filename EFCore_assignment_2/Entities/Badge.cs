namespace EFCore_assignment_2.Entities;

internal class Badge
{
    public int BadgeNumber { get; set; }
    public BadgesTier Tier { get; set; }
    public DateTime IssueDate { get; set; }
    public int AttendeeId { get; set; }
    public Attendee Attendee { get; set; } = default!;
}
