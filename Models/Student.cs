using System.ComponentModel.DataAnnotations;

namespace AcademyManagementSystem.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Имя обязательно")]
        [Display(Name = "Имя")]
        public string FirstName { get; set; } = string.Empty;  // ← Добавили инициализацию

        [Required(ErrorMessage = "Фамилия обязательна")]
        [Display(Name = "Фамилия")]
        public string LastName { get; set; } = string.Empty;   // ← Добавили инициализацию

        [EmailAddress(ErrorMessage = "Некорректный email")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;      // ← Добавили инициализацию

        [Display(Name = "Дата регистрации")]
        public DateTime EnrollmentDate { get; set; } = DateTime.Now;

        // Навигационные свойства
        public List<Grade> Grades { get; set; } = new List<Grade>();
    }
}