namespace QLBH_OnlineAPI.Models.ViewModels
{
    public class ProductViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public int Stock => Quantity; // Alias for frontend compatibility
        public string ImageUrl { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class ProductListViewModel
    {
        public List<ProductViewModel> Products { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string SearchKeyword { get; set; } = string.Empty;
        public int? CategoryFilter { get; set; }
        public string SortBy { get; set; } = "Name";
        public string SortDirection { get; set; } = "ASC";
    }

    public class CreateProductViewModel
    {
        public string ProductName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public List<CategorySelectItem> Categories { get; set; } = new();
    }

    public class CategorySelectItem
    {
        public int Id { get; set; }
        public int CategoryId => Id; // Alias for frontend compatibility
        public string Name { get; set; } = string.Empty;
        public string CategoryName => Name; // Alias for frontend compatibility
        public string Description { get; set; } = string.Empty;
    }
}