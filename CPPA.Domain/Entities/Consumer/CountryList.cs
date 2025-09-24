using CPPA.Domain.Entities.Base;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace CPPA.Domain.Entities.Consumer
{
    public class CountryList 
    {
        public int id { get; set; }
        public string name { get; set; }
        public int phonecode { get; set; }
        public string iso { get; set; }
    }
}