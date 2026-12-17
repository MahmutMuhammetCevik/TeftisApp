using System.ComponentModel.DataAnnotations;

namespace Core.DTOs.Departments
{
    public class DepartmentUpdateDto
    {
        [Required(ErrorMessage = "Birim kodu boş geçilemez.")]
        [MaxLength(50, ErrorMessage = "Birim kodu en fazla 50 karakter olabilir.")]

        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "Birim adı boş geçilemez.")]
        [MaxLength(150, ErrorMessage = "Birim adı en fazla 150 karakter olabilir.")]

        public string Name { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }
}
