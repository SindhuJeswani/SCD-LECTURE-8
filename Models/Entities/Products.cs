using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_Project_MVC.Models.Entities
{
    [Table("Products")]
    public class Products
    {
        [Column("product_id")]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProductId { get; set; }

        [Column("product_name")]
        [Required, StringLength(100)]
        public string ProductName { get; set; }

        [Column("price")]
        [Range(1,10000)]
        public decimal Price { get; set; }

        [Column("product_desc")]
        [Required, StringLength(200)]
        public string ProductDescription { get; set; }
    }
}
