using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class PhanMemViewModel
    {
        public int Id { set; get; }
        [MaxLength(50)]
        public string Ma { set; get; }
        public string Ten { set; get; }
        public bool Status { set; get; }
        //Add
        public bool Checked { set; get; }
    }
}