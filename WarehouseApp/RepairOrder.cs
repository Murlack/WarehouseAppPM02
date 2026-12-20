using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceApp
{
    public class RepairOrder
    {
        public int OrderId { get; set; }
        public string DeviceName { get; set; }
        public int PartId { get; set; }
        public int PartCount { get; set; }
        public decimal TotalCost { get; set; }
        public Statuses Status { get; set; }
        public RepairOrder(int orderId, string deviceName, int partId, int partCount, decimal totalCost, Statuses status)
        {
            OrderId = orderId;
            DeviceName = deviceName;
            PartId = partId;
            PartCount = partCount;
            TotalCost = totalCost;
            Status = status;

            if (Status == Statuses.in_the_assembly)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Заказ оформлен\nOrderId:{OrderId};\nDeviceName:{DeviceName};\nPartId:{PartId};\nPartCount:{PartCount};\nTotalCost:{TotalCost}\nStatus:{Status}\n");
                Console.ResetColor();
            }
            else {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Заказ оформлен\nOrderId:{OrderId};\nDeviceName:{DeviceName};\nPartId:{PartId};\nPartCount:{PartCount};\nTotalCost:{TotalCost}\nStatus:{Status}\n");
                Console.ResetColor();
            }
        }
    }
}
