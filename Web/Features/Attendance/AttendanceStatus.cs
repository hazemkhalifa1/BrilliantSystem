namespace BrilliantSystem.Web.Models;

public static class AttendanceStatus
{
    public const int EarlyLeave = 1;
    public const int OnTime = 2;
    public const int CheckedIn = 3;
    public const int LateArrival = 4;
    public const int LateAndEarlyLeave = 5;
    public const int Absent = 6;
    public const int PresentAtOtherLocation = 7;
    public const int Remote = 8;
    public const int Vacation = 9;
    public const int ReplacementDayOff = 10;
    public static readonly int[] All =
    {
        EarlyLeave, OnTime, CheckedIn, LateArrival,
        LateAndEarlyLeave, Absent, PresentAtOtherLocation, Remote, Vacation, ReplacementDayOff
    };

    public static string LabelKey(int status) => status switch
    {
        EarlyLeave => "attendance.earlyLeave",
        OnTime => "attendance.onTime",
        CheckedIn => "attendance.checkedIn",
        LateArrival => "attendance.late",
        LateAndEarlyLeave => "attendance.lateAndEarlyOut",
        Absent => "attendance.absent",
        PresentAtOtherLocation => "attendance.presentOtherLocation",
        Remote => "attendance.remote",
        Vacation => "attendance.vacation",
        ReplacementDayOff => "attendance.replacementDayOff",
        _ => "attendance.tracked"
    };

    public static string BadgeClass(int status) => status switch
    {
        OnTime => "badge--blue",
        CheckedIn => "badge--blue",
        PresentAtOtherLocation => "badge--blue",
        Remote => "badge--blue",
        EarlyLeave => "badge--amber",
        LateArrival => "badge--amber",
        LateAndEarlyLeave => "badge--red",
        Vacation => "badge--green",
        ReplacementDayOff => "badge--green",
        Absent => "badge--red",
        _ => "badge--black"
    };
}
