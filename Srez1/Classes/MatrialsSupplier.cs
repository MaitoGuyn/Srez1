using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Srez1.Classes
{
    public class MatrialsSupplier
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Material")]
        public int Material_id { get; set; }

        public Material Material;

        [ForeignKey("Supplier")]
        public int Supplier_Id { get; set; }

        public Supplier Supplier;

        public long Quanity { get; set; }
    }
}
