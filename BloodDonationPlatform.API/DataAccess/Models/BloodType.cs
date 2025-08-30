namespace BloodDonationPlatform.API.DataAccess.Models
{
    public class BloodType 
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public ICollection<Donor> Donors { get; set; }
        public ICollection<DonationRequest> DonationRequests { get; set; }
        public ICollection<Inventory> Inventory { get; set; }
    }
}
