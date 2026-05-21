using System.ComponentModel.DataAnnotations;

namespace FilmArsiv.Models
{
    public class Film
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Film adı zorunludur.")]
        [Display(Name = "Film Adı")]
        public string FilmAdi { get; set; }

        [Required(ErrorMessage = "Tür alanı zorunludur.")]
        public string Tur { get; set; }

        [Required(ErrorMessage = "Yönetmen zorunludur.")]
        public string Yonetmen { get; set; }

        [Required(ErrorMessage = "Yayın yılı zorunludur.")]
        [Display(Name = "Yayın Yılı")]
        public int YayinYili { get; set; }

        [Range(0, 10, ErrorMessage = "Puan 0 ile 10 arasında olmalıdır.")]
        public double Puan { get; set; }

        [Display(Name = "Afiş Resmi")]
        public string? AfisYolu { get; set; } // Veritabanında sadece resmin adını tutacağız
    }
}