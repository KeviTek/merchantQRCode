using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace MechantQRCode.Models
{
    [Table("utilisateur")]
    public class userMarchant
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        public int id { get; set; }
        public string nom { get; set; }
        public string numCompte { get; set; }
        public string email { get; set; }
        public string tel { get; set; }
        public Guid gu_id { get; set; }
        

    }
}