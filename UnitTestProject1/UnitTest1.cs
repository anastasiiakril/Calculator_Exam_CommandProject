using CalcClassBr;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTestProject1
{
    [TestClass]
    public class AddCalcClassTest
    {
        public TestContext TestContext { get; set; }

        [DataSource(
    "System.Data.SqlClient",
    @"Data Source=DESKTOP-OR78FTH\SQLEXPRESS;Initial Catalog=FORTEST;Integrated Security=True;TrustServerCertificate=True",
    "testValues",
    DataAccessMethod.Sequential)]
        [TestMethod]
        public void Calc_Add_FromDB()
        {
            //AAA
            //Arrange
            long a = Convert.ToInt64(TestContext.DataRow["a"]);
            long b = Convert.ToInt64(TestContext.DataRow["b"]);
            long expected = Convert.ToInt64(TestContext.DataRow["r"]);


            //Act
            long actual = CalcClass.Add(a, b);

            //Assert
            Assert.AreEqual(expected, actual);


        }


        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void AddInputTooBig()
        {

            long a = (long)int.MaxValue + 1;
            long b = 2;

            CalcClass.Add(a, b);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void AddOutputTooBig()
        {

            long a = int.MaxValue;
            long b = 2;

            CalcClass.Add(a, b);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void AddInputTooSmall()
        {

            long a = (long)int.MinValue - 1;
            long b = 2;

            CalcClass.Add(a, b);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void AddOutputTooSmall()
        {

            long a = int.MinValue;
            long b = -2;

            CalcClass.Add(a, b);
        }
    }
}



