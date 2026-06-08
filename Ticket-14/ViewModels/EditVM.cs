using System.ComponentModel.DataAnnotations;

namespace Ticket_14.ViewModels
{
    public class EditVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad mütləq daxil edilməlidir!")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Ad 3-50 simvol aralığında olmalıdır!")]
        [Display(Name = "FullName")]
        public string FullName { get; set; }
        [Required(ErrorMessage = "Vəzifə mütləq daxil edilməlidir!")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Vəzifə 3-50 simvol aralığında olmalıdır!")]
        [Display(Name = "Designation")]
        public string Designation { get; set; }
        public string? CurrentImage { get; set; }
        public IFormFile? Image { get; set; }
    }
}
