using System;
using System.Collections.Generic;
using System.Text;
using WarehouseLib;

namespace TestWarehouseLib
{
    [TestFixture]
    internal class WarehouseManagerTest
    {
        [SetUp]
        public void Setup()
        {
            Console.WriteLine("Setup()");
        }

        [TearDown]
        public void Teardown()
        {
            Console.WriteLine("Teardown()");
        }

        [Test]
        public void ReservePart_WarehouseManager_false()
        {
            //Arrange
            int id = 0;
            string name = "banana";
            int quantityInStock = 1000;
            decimal price = 120.54m;
            int count = 100;

            List<SparePart> spareParts = new List<SparePart>();
            spareParts.Add(new SparePart(
                    id: id,
                    name: name,
                    quantityInStock: quantityInStock,
                    price: price
                ));
            WarehouseManager warehouseManager = new(spareParts);

            Console.WriteLine($"ReservePart_WarehouseManager_true\n" +
                $"id:{id};\n" +
                $"name:{name};\n" +
                $"quantityInStock:{quantityInStock};\n" +
                $"price:{price};\n" +
                $"count:{count}");

            //Act

            decimal result = warehouseManager.ReservePart(-1, 100);

            //Assert

            Assert.That(result, Is.EqualTo(-1));
        }

        [Test]
        public void ReservePart_WarehouseManager_true()
        {
            //Arrange
            int id = 1;
            string name = "banana";
            int quantityInStock = 1000;
            decimal price = 120.54m;
            int count = 100;

            List<SparePart> spareParts = new List<SparePart>();
            spareParts.Add(new SparePart(
                    id: id,
                    name: name,
                    quantityInStock: quantityInStock,
                    price: price
                ));
            WarehouseManager warehouseManager = new(spareParts);

            Console.WriteLine($"ReservePart_WarehouseManager_true\n" +
                $"id:{id};\n" +
                $"name:{name};\n" +
                $"quantityInStock:{quantityInStock};\n" +
                $"price:{price};\n" +
                $"count:{count}");

            //Act

            decimal result = warehouseManager.ReservePart(id, 100);

            //Assert

            Assert.That(result, Is.EqualTo(price * count + 1500));
        }

        [Test]
        public void CheckAvailability_WarehouseManager_true()
        {
            //Arrange
            int id = 0;
            string name = "banana";
            int quantityInStock = 1000;
            decimal price = 120.54m;
            
            List<SparePart> spareParts = new List<SparePart>();
            spareParts.Add(new SparePart(
                    id:id,
                    name: name,
                    quantityInStock: quantityInStock,
                    price: price
                ));
            WarehouseManager warehouseManager = new (spareParts);

            Console.WriteLine($"CheckAvailability_WarehouseManager_true\n" +
                $"id:{id};\n" +
                $"name:{name};\n" +
                $"quantityInStock:{quantityInStock};\n" +
                $"price:{price};");

            //Act

            bool result = warehouseManager.CheckAvailability(id,quantityInStock);

            //Assert

            Assert.That( result, Is.True );
        }

        [Test]
        public void CheckAvailability_WarehouseManager_false()
        {
            //Arrange
            int id = 0;
            string name = "banana";
            int quantityInStock = 1000;
            decimal price = 120.54m;

            List<SparePart> spareParts = new List<SparePart>();
            spareParts.Add(new SparePart(
                    id: id,
                    name: name,
                    quantityInStock: quantityInStock,
                    price: price
                ));
            WarehouseManager warehouseManager = new(spareParts);

            Console.WriteLine($"CheckAvailability_WarehouseManager_false\n" +
                $"id:{id};\n" +
                $"name:{name};\n" +
                $"quantityInStock:{quantityInStock};\n" +
                $"price:{price};");

            //Act

            bool result = warehouseManager.CheckAvailability(id, quantityInStock + 50);

            //Assert

            Assert.That(result, Is.False);
        }
    }
}
