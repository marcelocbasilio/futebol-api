using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FutebolApi
{
    public class Time
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? City { get; set; }
        public int BrazilianTitles { get; set; }
        public int WorldTitles { get; set; }
    }
}