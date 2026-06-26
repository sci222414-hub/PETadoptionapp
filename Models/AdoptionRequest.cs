using System;
using System.ComponentModel.DataAnnotations;

namespace PETadoptionapp.Models
{
    public class AdoptionRequest
    {
        public int Id { get; set; }

        [Required]
        public int PetId { get; set; }

        // ربط الطلب بمعرف المستخدم الذي قام بتسجيل الدخول تلقائياً
        public int? UserId { get; set; }
        public User? User { get; set; }

        [Required(ErrorMessage = "الرجاء إدخال اسم المتقدم للطلب")]
        [Display(Name = "اسم المتقدم")]
        public string ApplicantName { get; set; } = string.Empty;

        [Required(ErrorMessage = "الرجاء إدخال رقم الهاتف للتواصل")]
        [Phone(ErrorMessage = "رقم الهاتف غير صحيح")]
        [Display(Name = "رقم الهاتف")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "الرجاء إدخال البريد الإلكتروني")]
        [EmailAddress(ErrorMessage = "البريد الإلكتروني غير صحيح")]
        [Display(Name = "البريد الإلكتروني")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "تاريخ ووقت الطلب")]
        public DateTime RequestDate { get; set; } = DateTime.Now;

        [Display(Name = "حالة الطلب")]
        public string Status { get; set; } = "معلق"; // معلق, مقبول, مرفوض

        // علاقة ربط مع الحيوان (Navigation Property)
        public Pet? Pet { get; set; }
    }
}