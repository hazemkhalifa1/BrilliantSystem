namespace BrilliantSystem.Application.Features.Employees.Dtos
{
    public record WorkforceReportPeriodDto
    {
        public int Year { get; set; }

        /// <summary>1-12, or 0 when the row is a year roll-up.</summary>
        public int Month { get; set; }

        /// <summary>Cumulative headcount at the end of the period (hired on/before its end).</summary>
        public int Total { get; set; }

        /// <summary>Headcount still active at the end of the period.</summary>
        public int Active { get; set; }

        /// <summary>Employees hired inside the period.</summary>
        public int NewHires { get; set; }

        /// <summary>Leavers dated inside the period (last-update proxy).</summary>
        public int Left { get; set; }

        public bool IsYear => Month == 0;
    }
}
