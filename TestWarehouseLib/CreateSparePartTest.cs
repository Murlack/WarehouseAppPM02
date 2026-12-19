using WarehouseLib;

namespace TestWarehouseLib
{
    [TestFixture]
    public class CreateSparePartTest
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
        public void Create_SparePare_id0_namebanana_quantityInStock1000_price150_true()
        {
            //Arrange
            int id = 0;
            string name = "banana";
            int quantityInStock = 1000;
            decimal price = 150;

            Console.WriteLine($"Create_SparePare_id0_namebanana_quantityInStock1000_price150_true \n" +
                $"id:{id};\n" +
                $"name:{name};\n" +
                $"quantityInStock:{quantityInStock};\n" +
                $"price:{price};\n");

            SparePart sparePart = new SparePart(
                id:id,
                name: name,
                quantityInStock: quantityInStock,
                price: price);

            //Act
            bool result = (
                sparePart.Id == id &&
                sparePart.Name == name &&
                sparePart.QuantityInStock == quantityInStock &&
                sparePart.Price == price) ? true : false;

            //Assert
            Assert.That(result, Is.True);
        }
    }
}
