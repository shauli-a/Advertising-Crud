namespace AdvertisingCrud.Models
{
    public class Advertiesment
    {

        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string Address { get; set; }
        public DateTime PostedDate { get; set; }

    }

}
