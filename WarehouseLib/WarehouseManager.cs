using System;
using System.Collections.Generic;
using System.Text;

namespace WarehouseLib
{
    public class WarehouseManager : IWarehouseService
    {
        readonly List<SparePart> SpareParts;
        readonly int DefaultCount = 5;
        public WarehouseManager()
        {
            SpareParts = new ();

            for (int i = 0; i < DefaultCount; i++)
            {
                try
                {
                    SpareParts.Add(new SparePart(
                        id: i,
                        name: "default_" + i,
                        quantityInStock: 100,
                        price: 500.5m * i
                    ));
                }
                catch (Exception ex)
                { 
                    Console.WriteLine(ex.Message);
                }
            }
        }

        public WarehouseManager(List<SparePart> spareParts)
        {
            SpareParts = spareParts;
        }

        public SparePart GetSparePartItem(int id)
        {
            return SpareParts.Find((SparePart item)=> item.Id == id);
        }

        public bool CheckAvailability(int partId, int requiredCount)
        {
            return SpareParts.Exists((SparePart item)=>
                item.Id == partId && item.QuantityInStock >= requiredCount
            );
        }

        public decimal ReservePart(int partId, int count)
        {
            decimal num = 0;

            SparePart? sparePart = SpareParts.Find((SparePart item) =>
            {
                if (item.Id == partId)
                {
                    num = item.Price * count;
                    return true;
                }
                return false;
            });

            if (sparePart != null)
            {
                SpareParts.Remove(sparePart);

                return sparePart.Price * count;
            }

            return -1;
        }
    }
}
