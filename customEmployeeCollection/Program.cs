using customEmployeeCollection;

Employee e1 = new("Asad Alei", 1101);
Employee e2 = new("Mohammad Umar", 1102);
Employee e3 = new("Emmanuel Peter", 1103);

MyCollection<Employee> employees = new();
employees.Add(e1);
employees.Add(e2);
employees.Add(e3);
employees.Add(e3);
employees.Add(e1);

employees.Remove(e2);

Console.WriteLine(employees.Get(2)?.EmpName);