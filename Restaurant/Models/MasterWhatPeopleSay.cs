using Restaurant.Models;
using System.ComponentModel.DataAnnotations;
namespace Restaurant.Models;
public class MasterWhatPeopleSay : BaseEntity
{
    public int MasterWhatPeopleSayId { get; set; }
    [Required(ErrorMessage = "Title Is Required")]
    [Display(Name = "Title")]
    public string MasterWhatPeopleSayTitle { get; set; } = null!;
    [Required(ErrorMessage = "Breef Is Required")]
    [Display(Name = "Breef")]
    public string MasterWhatPeopleSayBreef { get; set; } = null!;
    [Required(ErrorMessage = "Description Is Required")]
    [Display(Name = "Description")]
    public string MasterWhatPeopleSayDescription { get; set; } = null!;
    [Required(ErrorMessage = "Customer Name")]
    [Display(Name = "Customer Name")]
    public string CustomerName { get; set; } = null!;
    [Display(Name = "Customer Image")]
    public string? CustomerImageUrl { get; set; }


}
