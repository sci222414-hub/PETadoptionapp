using System.ComponentModel.DataAnnotations;

namespace PETadoptionapp.Models
{
    public class Pet
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "الرجاء إدخال اسم الحيوان")]
        [StringLength(50, ErrorMessage = "الاسم لا يمكن أن يتجاوز 50 حرفاً")]
        [Display(Name = "اسم الحيوان")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "الرجاء تحديد نوع الحيوان (قط، كلب، إلخ)")]
        [Display(Name = "النوع")]
        public string Type { get; set; } = string.Empty;

        [Range(0, 30, ErrorMessage = "الرجاء إدخال عمر منطقي بين 0 و 30 سنة")]
        [Display(Name = "العمر (بالسنوات)")]
        public int Age { get; set; }

        [Display(Name = "حالة التبني")]
        public bool IsAdopted { get; set; } = false;

        [Display(Name = "وصف الحيوان")]
        public string Description { get; set; } = string.Empty;
    
}
}
