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

            CreateOrder(0,20);
            CreateOrder(0,25);
        }
        static void CreateOrder(int partId, int requiredCount)
        {
            try {
                if (Manager.CheckAvailability(partId, requiredCount))
                {
                    SparePart? item = Manager.GetSparePartItem(partId);

                    RepairOrders.Add(new RepairOrder(
                        orderId: OrderCounter++,
                        deviceName: item.Name,
                        partId: partId,
                        partCount: requiredCount,
                        totalCost: Manager.ReservePart(partId, requiredCount) + 1500,
                        status: Statuses.in_the_assembly
                        ));
                }
                else
                {
                    RepairOrders.Add(new RepairOrder(
                        orderId: OrderCounter++,
                        deviceName: "по умолчанию",
                        partId: partId,
                        partCount: requiredCount,
                        totalCost: Manager.ReservePart(partId, requiredCount),
                        status: Statuses.in_the_assembly
                        ));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
