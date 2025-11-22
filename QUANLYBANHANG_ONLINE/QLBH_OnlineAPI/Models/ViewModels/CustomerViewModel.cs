namespace QLBH_OnlineAPI.Models.ViewModels
{
    public class CustomerViewModel
    {
        public decimal CustomerId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public DateOnly? BirthDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalSpent { get; set; }
        public string Status { get; set; } = "Active";
    }

    public class CustomerListViewModel
    {
        public List<CustomerViewModel> Customers { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string SearchKeyword { get; set; } = string.Empty;
        public string StatusFilter { get; set; } = "All";
        public string SortBy { get; set; } = "FullName";
        public string SortDirection { get; set; } = "ASC";
    }

    public class CustomerDetailViewModel
    {
        public CustomerViewModel Customer { get; set; } = new();
        public List<OrderSummaryViewModel> RecentOrders { get; set; } = new();
        public CustomerStatisticsViewModel Statistics { get; set; } = new();
    }

    public class CustomerStatisticsViewModel
    {
        public int TotalOrders { get; set; }
        public decimal TotalSpent { get; set; }
        public decimal AverageOrderValue { get; set; }
        public DateTime? LastOrderDate { get; set; }
        public string FavoriteCategory { get; set; } = string.Empty;
    }

    public class OrderSummaryViewModel
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public int ItemCount { get; set; }
    }
}