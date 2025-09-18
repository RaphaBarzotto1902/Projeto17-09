using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Projeto
{
    public class Person
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Role { get; set; }

        public Person() { }
        public Person(int id, string name, string Role)
        {
            Id = id;
            name = name;
            Role = Role;
        }
    }
}