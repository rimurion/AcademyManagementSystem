using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AcademyManagementSystem.Models
{
    public class Grade
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Оценка обязательна")]
        [Range(0, 100, ErrorMessage = "Оценка должна быть от 0 до 100")]
        [Display(Name = "Оценка")]
        public int Score { get; set; }

        [Display(Name = "Дата выставления")]
        public DateTime DateAssigned { get; set; } = DateTime.Now;

        [Display(Name = "Комментарий")]
        [StringLength(500, ErrorMessage = "Комментарий не должен превышать 500 символов")]
        public string? Comment { get; set; }

        // Внешние ключи
        [Display(Name = "Студент")]
        public int StudentId { get; set; }

        [Display(Name = "Курс")]
        public int CourseId { get; set; }

        // Навигационные свойства
        [ForeignKey("StudentId")]
        public Student? Student { get; set; }

        [ForeignKey("CourseId")]
        public Course? Course { get; set; }
    }
}