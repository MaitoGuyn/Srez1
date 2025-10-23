using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Srez1.Classes
{
    public class Material
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }

        [ForeignKey("MaterialType")]
        public string MatrialType_Id { get; set; }

        public MaterialType MaterialType;
        public decimal PriceUnitMaterial { get; set; }
        public decimal QuantityStock { get; set; }
        public decimal MinQuantity { get; set; }
        public int QuantityPackage { get; set; }

        [ForeignKey("UnitsOfMeasurement")]
        public int Units_of_measurement { get; set; }

        public UnitsOfMeasurement UnitsOfMeasurement;

        [ForeignKey("Product")]
        public int Product_Id { get; set; }
        public Product Product;
    }
}
