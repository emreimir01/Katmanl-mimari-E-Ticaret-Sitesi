
using System.ComponentModel.DataAnnotations;

namespace KurumsalWebSitesi.Core.Entities
{
    public class Product
    {
        public int Id { get; set; }
        [Display(Name = "Kategori Adı"), StringLength(50), Required(ErrorMessage = "{0} Boş Geçilemez!")]
        public string Name { get; set; }
        [Display(Name = " Kategori Açıklaması"), DataType(DataType.MultilineText)]
        public string? Description { get; set; }
        [Display(Name = "Kategori Resmi"), StringLength(150)]
        public string? Image { get; set; }
        [Display(Name = "Eklenme Tarihi"), ScaffoldColumn(false)] // ScaffoldColumn false ile bu alanın otomatik olarak oluşturulmasını engelliyoruz.
        public DateTime CreateDate { get; set; }
        [Display(Name = "Durum")]
        public bool IsActive { get; set; }
        [Display(Name = "Anasayfa")]
        public bool IsHome { get; set; }
        [Display(Name = "Stok"), Required(ErrorMessage = "{0} Boş Geçilemez!")]
        public int Stock { get; set; }
        [Display(Name = "Fiyat"), Required(ErrorMessage = "{0} Boş Geçilemez!")]
        public decimal Price { get; set; }
        [Display(Name = "Kategori")]
        public int CategoryId { get; set; }
        [Display(Name = "Kategori")]
        public Category? Category { get; set; }
    }
}
