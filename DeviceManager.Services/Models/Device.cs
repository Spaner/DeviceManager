namespace DeviceManager.API.Domain
{
    public class Device
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Brand { get; set; }

        public string State { get; set; }
        public DateTime CreationTime { get; set; }
    }
}
