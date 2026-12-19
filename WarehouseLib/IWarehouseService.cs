using System;
using System.Collections.Generic;
using System.Text;

namespace WarehouseLib
{
    internal interface IWarehouseService
    {
        bool CheckAvailability(int partId, int requiredCount); // проверяет, достаточно ли деталей на складе. 
        decimal ReservePart(int partId, int count); // списывает указанное количество деталей со склада и возвращает общую стоимость зарезервированных запчастей.
    }
}
