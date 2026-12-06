using System.ComponentModel.DataAnnotations;

namespace GymSessionDemo1.ViewModels.PlanViewModels
{
    public class UpdatePlanViewModel
    {
        [Display(Name ="plan")] // for security change label name
        public string PlanName { get; set; } = default!; // اللي محتاجه اغير اسمها هي الحاجه اللي انا منعاه انه يكتب فيها اصلا
        [Required(ErrorMessage = "Description is requires")]
        [StringLength(200,MinimumLength = 5, ErrorMessage = "Description must be between 5 and 200")]

        public string Description { get; set; } = default!;

        [Required(ErrorMessage ="Price is Required")]
        [Range(0.1, 10000, ErrorMessage = "price is between 0.1 and 10000")]
        [Display(Name ="Price [EGP]")] // UI hint
        public decimal Price { get; set; }
        [Required(ErrorMessage = "DurationDays is Required")]
        [Range(1, 365, ErrorMessage = "Duration Days must be between 1 and 365")]
        public int DurationDays { get; set; }
    }
}
