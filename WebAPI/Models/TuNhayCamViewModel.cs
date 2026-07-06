using Data.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class TuNhayCamViewModel: IAuditable
    {
        public int Id { get; set; }
        public string Ten { get; set; }
    }
}