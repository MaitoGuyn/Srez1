using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Srez1.Classes
{
    public class Product
    {
        [Key]
        public int Id { get; set; }
        [ForeignKey("ProductType")]
        public int ProductType_Id { get; set; }

        public ProductType ProductType;
        public string Name { get; set; }
        public string Description { get; set; }
        public string ImgUrl { get; set; }
        public long MinCostForPartner { get; set; }
    }
}
