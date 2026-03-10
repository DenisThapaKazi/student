using System.ComponentModel.DataAnnotations;

namespace StudentModelViewController.Models
{
    public class Student
    {
        [Key]
        [Display(Name = "Student ID")]
        public int  ID { get; set; }

        [Display(Name = "Student Name")]
        public required string Name { get; set; }

        [Display(Name = "Student Email")]
        public string Email { get; set; }

        public string Course { get; set; }

        [Display(Name = "EnrolledDate")]
        public DateTime EnrolledDate { get; set; }
    }
}
