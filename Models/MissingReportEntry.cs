using System;
using System.ComponentModel.DataAnnotations;

namespace MissingReport.Models
{
    public class MissingReportEntry
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Full Name")]
        public string Name { get; set; }

        [Required]
        [Display(Name = "Age")]
        public int Age { get; set; }

        [Required]
        [Display(Name = "Date Missing")]
        [DataType(DataType.Date)]
        public DateTime DateMissing { get; set; }

        [Display(Name = "Status")]
        public string Status { get; set; } = "Missing";

        public string PhotoUrl { get; set; } = "";

        [Required]
        [Display(Name = "Gender")]
        public string Gender { get; set; }

        [Required]
        [Display(Name = "Last Seen Location")]
        public string LastSeenLocation { get; set; }

        [Required]
        [Display(Name = "Description")]
        public string Description { get; set; }

        [Required]
        [Display(Name = "Address")]
        public string Address { get; set; }

        [Required]
        [Display(Name = "Contact Number")]
        [DataType(DataType.PhoneNumber)]
        public string ContactNumber { get; set; }
    }
}
