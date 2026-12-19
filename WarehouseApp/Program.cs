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
            CreateOrder(0,20);
            CreateOrder(0,20);
            CreateOrder(0,20);
            CreateOrder(0,20);
        }
        static void CreateOrder(int partId, int requiredCount)
        {
            try {
                if (Manager.CheckAvailability(partId, requiredCount))
                {
                    RepairOrders.Add(new RepairOrder(
                        orderId: OrderCounter++,
                        deviceName: Manager.GetSparePartItem(partId).Name,
                        partId: partId,
                        partCount: requiredCount,
                        totalCost: Manager.ReservePart(partId, requiredCount),
                        status: Statuses.in_the_assembly
                        )
                    );
                }
                else
                {
                    RepairOrders.Add(new RepairOrder(
                        orderId: OrderCounter++,
                        deviceName: "на поставку",
                        partId: partId,
                        partCount: requiredCount,
                        totalCost: 0,
                        status: Statuses.It_is_awaiting_delivery
                        )
                    );
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ex.Message);
                Console.ResetColor();
            }
        }
    }
}
