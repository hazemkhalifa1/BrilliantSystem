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
        [Display(Name = "Half-unPaid")]
        HU,
        [Display(Name = "Half-Cas")]
        HC,
        [Display(Name = "Half-Ann")]
        HA,
        [Display(Name = "Maternity")]
        MT,
        [Display(Name = "Marriage")]
        MR,
        [Display(Name = "Mortality")]
        MO,
        [Display(Name = "Milatery")]
        MI,
        [Display(Name = "Haj")]
        J,
        [Display(Name = "Compensatory")]
        CO,
    }
}
