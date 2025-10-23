using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Srez1.Classes
{
    public class Bid
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Employer")]
        public int Employer_id { get; set; }

        public Employer Employer;

        [ForeignKey("Partner")]
        public int Partner_id { get; set; }

        public Partner Partner;

        [ForeignKey("Product")]
        public int Product_id { get; set; }

        public Product Product;
    }
}
