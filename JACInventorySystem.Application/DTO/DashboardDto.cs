namespace JACInventorySystem.Application.DTO
{
    public class DashboardDto
    {
        public decimal InventoryValue { get; set; }
        public int StockAvailable { get; set; }

        public int DaysSinceLastStockCheck { get; set; }
        public int LowStockItems { get; set; }
        public int AllItemGroups { get; set; }
        public int AllItems { get; set; }
        public int OutOfStockProducts { get; set; }
        public List<string> ActiveItemNames { get; set; } = new();
        public List<int> ActiveItemCounts { get; set; } = new();
        public List<string> TopSellingItemNames { get; set; } = new();
        public List<int> TopSellingItemSales { get; set; } = new();
        public int OrdersToday { get; set; }
        public decimal SalesGrowthPercent { get; set; }
        public List<decimal> MonthlySales { get; set; } = new();
        public List<string> MonthlyLabels { get; set; } = new();

    }
}