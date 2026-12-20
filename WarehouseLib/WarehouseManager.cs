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

            for (int i = 1; i < DefaultCount; i++)
            {
                SpareParts.Add(new SparePart(
                       id: i,
                       name: "default_" + i,
                       quantityInStock: 100,
                       price: 500.5m * i
                   ));
            }
        }

        public WarehouseManager(List<SparePart> spareParts)
        {
            SpareParts = spareParts;
        }

        public SparePart GetSparePartItem(int partId)
        {
            if (partId < 0)
            {
                throw new PartNotFoundException($"{GetSparePartItem} partId:{partId}");
            }

            return SpareParts.Find((SparePart item)=> item.Id == partId);
        }

        public bool CheckAvailability(int partId, int requiredCount)
        {
            return SpareParts.Exists((SparePart item) => item.Id == partId && item.QuantityInStock >= requiredCount);
        }
        public bool CheckId(int Id)
        {
            return SpareParts.Exists((SparePart item) => item.Id == Id);
        }

        public decimal ReservePart(int partId, int count)
        {
            SparePart? sparePart = SpareParts.Find((SparePart item) => (item.Id == partId) ? true : false);

            int index = SpareParts.IndexOf(sparePart);

            if (index > -1)
            {
                if (SpareParts[index].QuantityInStock >= count)
                {
                    SpareParts[index].QuantityInStock -= count;
                    return SpareParts[index].Price * count + 1500;
                }
            }

            return 0;
        }
    }
}
