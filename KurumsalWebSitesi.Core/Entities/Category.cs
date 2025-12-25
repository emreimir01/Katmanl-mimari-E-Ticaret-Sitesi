using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KurumsalWebSitesi.Core.Entities
{
    public class Category
    {
        public int Id { get; set; }
        [Display(Name = "Kategori Adı"), StringLength(50), Required(ErrorMessage= "{0} Boş Geçilemez!")]
        public string Name { get; set; }
        [Display(Name =" Kategori Açıklaması"), DataType(DataType.MultilineText)]
        public string? Description { get; set; }
        [Display(Name ="Kategori Resmi"), StringLength(150)]
        public string? Image { get; set; }
        [Display(Name= "Eklenme Tarihi"), ScaffoldColumn(false)] // ScaffoldColumn false ile bu alanın otomatik olarak oluşturulmasını engelliyoruz.
        public DateTime CreateDate { get; set; }
        [Display(Name = "Durum")]
        public bool IsActive { get; set; }
        public IList<Product>? Products { get; set; }
    }
}
