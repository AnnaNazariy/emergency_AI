namespace EmergencyDispatchSystem.Models;

public enum IncidentStatus
{
    New = 0,
    InProgress = 1,
    Assigned = 2,
    Completed = 3,
    Cancelled = 4
}

public enum IncidentSource
{
    Text = 0,
    Audio = 1,
    Manual = 2,
    Api = 3
}

public enum UrgencyLevel
{
    LOW = 0,
    MEDIUM = 1,
    HIGH = 2,
    CRITICAL = 3
}

public enum UnitType
{
    Fire = 0,
    Police = 1,
    Medical = 2,
    Gas = 3,
    Rescue = 4,
    Utility = 5
}

public enum VehicleStatus
{
    Available = 0,
    Busy = 1,
    Offline = 2,
    Maintenance = 3
}

public enum CrewStatus
{
    Available = 0,
    Busy = 1,
    Offline = 2
}

public enum AssignmentStatus
{
    Recommended = 0,
    Confirmed = 1,
    Sent = 2,
    Accepted = 3,
    Arrived = 4,
    Completed = 5,
    Cancelled = 6
}