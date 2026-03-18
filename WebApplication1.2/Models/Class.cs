using System.ComponentModel.DataAnnotations;
namespace Calculator.Models
{
    public class Class
    {
        [Required(ErrorMessage = "Пожалуйста, введите первое число")]
        [Range(typeof(sbyte), "-128", "127", ErrorMessage = "Число должно быть от -128 до 127")]
        [Display(Name = "Первое число")]
        public sbyte firstnum { get; set; }

        [Required(ErrorMessage = "Пожалуйста, введите второе число")]
        [Display(Name = "Второе число")]
        public double secondnum { get; set; }

        [Display(Name = "Результат")]
        public double Result { get; set; }

        [Required(ErrorMessage = "Пожалуйста, выберите операцию")]
        [Display(Name = "Операция")]
        public string oper { get; set; }
    }
}
