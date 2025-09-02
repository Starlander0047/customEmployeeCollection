using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace customEmployeeCollection
{
    internal class Employee(string eName, int eID)
    {
        public string EmpName { get; set; } = eName;
        public int EmpID { get; } = eID;

    }
}
