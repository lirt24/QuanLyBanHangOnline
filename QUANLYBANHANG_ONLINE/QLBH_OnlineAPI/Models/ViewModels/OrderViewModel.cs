namespace QLBH_OnlineAPI.Models.ViewModels
{
    public class OrderViewModel
    {
        public int OrderId { get; set; }
        public decimal CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Pending";
        public string PaymentMethod { get; set; } = string.Empty;
        public string ShippingAddress { get; set; } = string.Empty;
        public List<OrderItemViewModel> Items { get; set; } = new();
    }

    public class OrderItemViewModel
    {
        public int ItemId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductImage { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public decimal Quantity { get; set; }
        public decimal TotalPrice { get; set; }
    }

    public class OrderListViewModel
    {
        public List<OrderViewModel> Orders { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string SearchKeyword { get; set; } = string.Empty;
        public string StatusFilter { get; set; } = "All";
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string SortBy { get; set; } = "OrderDate";
        public string SortDirection { get; set; } = "DESC";
    }

    public class OrderDetailViewModel
    {
        public OrderViewModel Order { get; set; } = new();
        public List<OrderStatusHistoryViewModel> StatusHistory { get; set; } = new();
        public OrderStatisticsViewModel Statistics { get; set; } = new();
    }

    public class OrderStatusHistoryViewModel
    {
        public string Status { get; set; } = string.Empty;
        public DateTime ChangeDate { get; set; }
        public string ChangedBy { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }

    public class OrderStatisticsViewModel
    {
        public int TotalItems { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Tax { get; set; }
        public decimal ShippingFee { get; set; }
        public decimal Discount { get; set; }
        public decimal FinalTotal { get; set; }
    }

    public class CreateOrderViewModel
    {
        public decimal CustomerId { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string ShippingAddress { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public List<CreateOrderItemViewModel> Items { get; set; } = new();
    }

    public class CreateOrderItemViewModel
    {
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}