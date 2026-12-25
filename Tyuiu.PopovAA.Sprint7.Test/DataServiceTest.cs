using Tyuiu.PopovAA.Sprint7.Lib;
namespace Tyuiu.PopovAA.Sprint7.Test
{
    [TestClass]
    public sealed class DataServiceTest 
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            string[] employee =
            {
                "1", "Иванов", "Иван", "Иванович",
                "г. Тюмень", "+79000000000",
                "15.05.2000", "Программист", "IT",
                "01.09.2023", "Высшее", "50000"
            };

            ds.AddEmployee(employee);

            Assert.AreEqual(1, ds.GetCount());
        }

        [TestMethod]
        public void GetSumSalary_Test()
        {
            DataService ds = new DataService();

            string[] employee =
            {
                "1", "Иванов", "Иван", "Иванович",
                "г. Тюмень", "+79000000000",
                "15.05.2000", "Программист", "IT",
                "01.09.2023", "Высшее", "50000"
            };

            ds.AddEmployee(employee);

            Assert.AreEqual(50000.0, ds.GetSumSalary(), 0.001);
        }
    }
}
