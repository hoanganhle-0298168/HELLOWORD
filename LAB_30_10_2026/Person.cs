using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_30_10_2026
{
    public class Person
    {
        public string name;
        public int height;
        public int weight;
        public bool ismale;
        public Person(string name, int height, int weight, bool ismale)
        {
            this.name = name;
            this.height = height;
            this.weight = weight;
            this.ismale = ismale;
        }

    }
}
