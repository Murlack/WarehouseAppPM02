using WarehouseLib;

namespace ServiceApp
{
    internal class Program
    {
        static List<RepairOrder> RepairOrders;
        static WarehouseManager Manager;
        static int OrderCounter;
        static void Main(string[] args)
        {
            RepairOrders = new();
            Manager = new();
            OrderCounter = 0;

            CreateOrder(1,20);
            CreateOrder(1,20);
            CreateOrder(1,20);
            CreateOrder(1,20);
            CreateOrder(1,20);
            CreateOrder(1,20);
            CreateOrder(0,20);
            CreateOrder(0,20);
            CreateOrder(0,20);
            CreateOrder(0,20);
        }
        static void CreateOrder(int partId, int requiredCount)
        {
            try {
                if (!Manager.CheckId(partId))
                {
                    throw new PartNotFoundException($"Данный id:{partId} не существует");
                }

                RepairOrders.Add(new RepairOrder(
                        orderId: OrderCounter++,
                        deviceName: Manager.GetSparePartItem(partId).Name,
                        partId: partId,
                        partCount: requiredCount,
                        status: (Manager.CheckAvailability(partId, requiredCount)) ? Statuses.in_the_assembly : Statuses.It_is_awaiting_delivery,
                        totalCost: Manager.ReservePart(partId, requiredCount)
                        )
                    );
            }
            catch (PartNotFoundException ex){}
        }
    }
}
