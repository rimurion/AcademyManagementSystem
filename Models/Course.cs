using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AcademyManagementSystem.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название курса обязательно")]
        [Display(Name = "Название курса")]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "Описание")]
        public string? Description { get; set; }

        [Range(1, 200, ErrorMessage = "Количество часов должно быть от 1 до 200")]
        [Display(Name = "Часы")]
        public int DurationHours { get; set; }

        // Навигационные свойства
        public List<Grade> Grades { get; set; } = new List<Grade>();
    }
}