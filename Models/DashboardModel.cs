namespace InventorySystem.Models
{
    public class DashboardModel
    {
        public decimal Sales { get; set; }      // Type: money -> decimal
        public decimal Profit { get; set; }     // Type: money -> decimal
        public int PurchaseItem { get; set; }   // Type: int
        public int Orders { get; set; }         // Type: int
        public decimal Cost { get; set; }       // Type: money -> decimal
        public int QuantityInHand { get; set; } // Type: int
        public int NumberOfUsers { get; set; }  // Type: int
        public List<iteminventory> lowstocks { get; set; }
        public List<iteminventory> sellingstocks { get; set; }
        public List<int> chartpurchaseditems {get; set;}
        public List<int> charttotalorders {get; set;}
        public List<string> chartmonths {get; set; }
    }

    public class iteminventory
    {
        public int id { get; set; }
        public string productname { get; set; }
        public int stockleft { get; set; }
        public decimal totalsales { get; set; }

    }

}
