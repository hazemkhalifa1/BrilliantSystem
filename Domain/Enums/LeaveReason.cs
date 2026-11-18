using System.ComponentModel.DataAnnotations;

namespace BrilliantSystem.Domain.Enums
{
    public enum LeaveReason
    {
        [Display(Name = "Annual")]
        A,
        [Display(Name = "Casual")]
        C,
        [Display(Name = "Sick")]
        S,
        [Display(Name = "UnPaid")]
        U,
        [Display(Name = "Maternity")]
        MT = 7,
        [Display(Name = "Marriage")]
        MR = 8,
        [Display(Name = "Mortality")]
        MO = 9,
        [Display(Name = "Milatery")]
        MI = 10,
        [Display(Name = "Haj")]
        J = 11,
        [Display(Name = "Replacement Day Off")]
        RD = 12,
    }
}
