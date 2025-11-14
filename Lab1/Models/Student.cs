using System.ComponentModel.DataAnnotations;

namespace Lab1.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Email bat buoc phai duoc nhap")]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", ErrorMessage = "Email khong hop le")]
        public string? Email { get; set; }
        public string? Photo { get; set; }

        [StringLength(100, MinimumLength = 8, ErrorMessage = "Mat khau phai co do dai tu 8 den 100 ky tu")]
        [Required]
        public string? Password { get; set; }

        [Required]
        public Branch? Branch { get; set; }

        [Required]
        public Gender? Gender { get; set; }
        public bool IsRegular { get; set; }

        [Required]
        [DataType(DataType.MultilineText)]
        public string? Address { get; set; }

        [Required]
        [Range(typeof(DateTime), "1/1/1963", "31/12/2005", ErrorMessage = "Ngay sinh phai trong khoang tu 01/01/1963 den 31/12/2005")]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [Range(0.0, 10.0, ErrorMessage = "Diem phai trong khoang tu 0.0 den 10.0")]
        public double? Diem { get; set; }

    }
}
