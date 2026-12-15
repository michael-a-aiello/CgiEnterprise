namespace CgiEnterprise.Infrastructure.Tickets;

/// <summary>Reference data ids shared with the K2 application (same k2cosd database).</summary>
internal static class TicketConstants
{
    public static readonly Guid StatusActive = Guid.Parse("4C649F36-0F75-44F9-A187-21BB5369D954");
    public static readonly Guid StatusAssigned = Guid.Parse("DBFFBB4C-9555-49BF-AD75-099FB23E0D55");
    public static readonly Guid StatusAccepted = Guid.Parse("EC116A1F-EFA7-470C-A623-EDCD4BAA19F5");
    public static readonly Guid StatusClosed = Guid.Parse("A48ABF32-D7E8-4D21-BB54-C585FE99C62A");
    public static readonly Guid StatusCompleted = Guid.Parse("9063B581-CDE9-47D4-A310-94B9A2433C44");
    public static readonly Guid StatusOnHold = Guid.Parse("02A0C22A-D307-42FA-8D8B-A3B05CAED1F8");

    public static readonly Guid CommentTypeWorkRequestDescription = Guid.Parse("F87C28F6-8E40-44D8-8AF1-C3E44A19F73C");
}
