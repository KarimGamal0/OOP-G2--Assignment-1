using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.UserDefined
{
    public struct Person
    {
        public String Name { get; set; }

        public int Age {  get; set; }

        public Person(String name,int age)
        {
            Name = name; Age = age;
        }
    }
}
