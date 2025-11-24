namespace CarRentalManagement.Domain
{
    public class Make : BaseDomainModel
    {
        public string? Name { get; set; }
        public int ModelId { get; internal set; }
    }
}