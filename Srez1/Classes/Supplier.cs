using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Srez1.Classes
{
    public class Supplier
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }

        [ForeignKey("SupplierType")]
        public int SupplierType_Id { get; set; }
        public SupplierType SupplierType;
        public long INN { get; set; }
        public int Rating { get; set; }
        public DateTime DateStartWorkSupplier { get; set; }
    }
}
