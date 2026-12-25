using System.IO;
namespace Tyuiu.PopovAA.Sprint7.Lib
{
    public class DataService
    {
        private string[,] Employees = new string[0, 12];
        public string[,] GetEmployees()
        {
            return Employees;
        }

        public void AddEmployee(string[] employee)
        {
            int rows = Employees.GetLength(0);
            int columns = Employees.GetLength(1);

            string[,] newEmployees = new string[rows + 1, columns];

            for (int i = 0; i < Employees.GetLength(0); i++)
            {
                for (int j = 0; j < Employees.GetLength(1); j++)
                {
                    newEmployees[i, j] = Employees[i, j];
                }
            }

            for (int j = 0; j < columns; j++)
            {
                newEmployees[rows, j] = employee[j];
            }

            Employees = newEmployees;
        }


        public void DeleteEmployee(int rowIndex)
        {
            int rows = Employees.GetLength(0);
            int columns = Employees.GetLength(1);
            if (rowIndex < 0 || rowIndex >= rows)
            {
                return;
            }
            else
            {
                string[,] newEmployees = new string[rows - 1, columns];
                int newRow = 0;
                for (int i = 0; i < rows; i++)
                {
                    if (i != rowIndex)
                    {
                        for (int j = 0; j < columns; j++)
                        {
                            newEmployees[newRow, j] = Employees[i, j];
                        }
                        newRow++;
                    }
                }

                Employees = newEmployees;
            }
        }

        public void EditEmployee(int rowIndex, string[] employee)
        {
            int rows = Employees.GetLength(0);

            if (rowIndex < 0 || rowIndex >= rows)
            {
                return;
            }

            int columns = Employees.GetLength(1);

            for (int j = 0; j < columns; j++)
            {
                Employees[rowIndex, j] = employee[j];
            }
        }

        public int GetCount()
        {
            return Employees.GetLength(0);
        }


        public double GetSumSalary()
        {
            double sum = 0;
            for (int i = 0; i < Employees.GetLength(0); i++)
            {
                sum += Convert.ToDouble(Employees[i, 11]);
            }
            return sum;
        }

        public double GetAverageSalary()
        {
            if (Employees.GetLength(0) != 0)
            {
                return GetSumSalary() / Employees.GetLength(0);
            }
            else
            {
                return 0;
            }
        }

        public double GetMinSalary()
        {
            if (Employees.GetLength(0) != 0)
            {
                double minsal = double.MaxValue;
                for (int i = 0; i < Employees.GetLength(0); i++)
                {
                    double salary = Convert.ToDouble(Employees[i, 11]);

                    if (salary < minsal)
                    {
                        minsal = salary;
                    }
                }
                return minsal;
            }
            else
            {
                return 0;
            }
        }

        public double GetMaxSalary()
        {
            if (Employees.GetLength(0) != 0)
            {
                double maxsal = 0;
                for (int i = 0; i < Employees.GetLength(0); i++)
                {
                    double salary = Convert.ToDouble(Employees[i, 11]);

                    if (salary > maxsal)
                    {
                        maxsal = salary;
                    }
                }
                return maxsal;
            }
            else
            {
                return 0;
            }
        }

        public int SearchEmployee(string lastName)
        {
            for (int i = 0; i < Employees.GetLength(0); i++)
            {
                if (Employees[i, 1] == lastName)
                {
                    return i;
                }
            }

            return -1;
        }

        public void SortEmployees()
        {
            int rows = Employees.GetLength(0);
            int columns = Employees.GetLength(1);

            for (int i = 0; i < rows - 1; i++) 
            {
                for (int j = 0; j < rows - i - 1; j++)
                {
                    if (string.Compare(Employees[j, 1], Employees[j + 1, 1]) > 0)
                    {
                        string[] temp = new string[columns];
                        for (int z = 0; z < temp.Length; z++)
                        {
                            temp[z] = Employees[j, z];
                        }

                        for (int z = 0; z < columns; z++)
                        {
                            Employees[j, z] = Employees[j + 1, z];
                        }

                        for (int z = 0; z < columns; z++)
                        {
                            Employees[j + 1, z] = temp[z];
                        }
                    }
                }
            }
        }

        public string[,] FilterEmployees(string department)
        {
            int count = 0;
            for (int i = 0; i < Employees.GetLength(0); i++)
            {
                if (Employees[i, 8] == department)
                {
                    count++;
                }
            }

            int columns = Employees.GetLength(1);

            string[,] filteredEmployees = new string[count, columns];

            int newRow = 0;

            for (int i = 0; i < Employees.GetLength(0); i++)
            {
                if (Employees[i, 8] == department)
                {
                    for (int j = 0; j < columns; j++)
                    {
                        filteredEmployees[newRow, j] = Employees[i, j];

                    }
                    newRow++;
                }
            }
            return filteredEmployees;
        }
    }
}
