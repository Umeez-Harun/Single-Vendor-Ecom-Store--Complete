using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts.Enums
{
    public enum OrderStatus
    {
        PendingPayment, Paid, Processing, Shipped, Delivered, Cancelled, Returned, Expired, Failed
    }
}
