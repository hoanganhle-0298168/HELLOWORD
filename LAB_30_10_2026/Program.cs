using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_30_10_2026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person[] people = new Person[5];
            people[0] = new Person("Nguyen Van Muoi", 170, 60, true);
            people[1] = new Person("Dao Tran Khanh Huy", 160, 50, true);
            people[2] = new Person("Siro", 180, 70, true);
            people[3] = new Person("Ronaldo", 150, 40, false);
            people[4] = new Person("Vu Quang Hung", 190, 80, true);

            for (int i = 0; i <=4; i++)
            {
                Console.WriteLine(people[i].name+"\t"+people[i].height+"\t"+people[i].weight+"\t"+people[i].ismale);
            }
        }
    }
}

