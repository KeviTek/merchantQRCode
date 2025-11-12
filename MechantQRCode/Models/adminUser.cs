using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace MechantQRCode.Models
{
    [Table("admin_user")]
    public class adminUser
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]


        public int id { get; set; }
        public string username { get; set; }
    }
}