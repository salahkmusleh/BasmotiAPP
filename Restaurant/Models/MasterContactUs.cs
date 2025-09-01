using System.ComponentModel.DataAnnotations;

namespace Restaurant.Models
{
    public class MasterContactUs : BaseEntity
    {
        [Key]
        public int MasterContactUsId { get; set; }

        [Required(ErrorMessage = "Title Is Required")]
        [Display(Name = "Title")]
        public string MasterContactUsTitle { get; set; } = null!;
        [Required(ErrorMessage = "Breef Is Required")]
        [Display(Name = "Breef")]
        public string MasterContactUsBreef { get; set; } = null!;
        [Required(ErrorMessage = "Location Is Required")]
        [Display(Name = "Location")]
        public string MasterContactUsLocation { get; set; } = null!;
        [Required(ErrorMessage = "Phone Is Required")]
        [Display(Name = "Phone")]
        public string MasterContactUsPhone { get; set; } = null!;
        [Required(ErrorMessage = "Email Is Required")]
        [Display(Name = "Email")]
        public string MasterContactUsEmail { get; set; } = null!;
    }
}
