namespace LTShop232.Razor.VMs
{
    public class AddressVm
    {
        public int AddressId { get; set; }
        public string? DetailAddress { get; set; }   // cho phép null
        public string? ReceiverName { get; set; }
        public string? PhoneNumber { get; set; }
        public bool IsDefault { get; set; }
    }
}