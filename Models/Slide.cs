using cctv.Models.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace cctv.Models
{
    public class Slide : BaseEntity
    {
        public string FullName {  get; set; }
        public string Designation { get; set; }
        public string? Image {  get; set; }
        [NotMapped]
         public IFormFile Photo { get; set; }
    }
}
