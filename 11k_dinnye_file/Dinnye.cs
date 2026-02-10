using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11k_dinnye_file
{
    public class Dinnye
    {
        public string type { get; set; }
        public double weight { get; set; }
        public Dinnye(string[] data)
        {
            type = data[0];
            weight = double.Parse(data[1]);
        }
        public override string ToString()
        {
            return $"Típus: {type} - súly: {weight}kg";
        }
    }
}
