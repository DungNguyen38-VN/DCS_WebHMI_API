namespace DCS_WebHMI.Domain.Result
{
    public class CrewStatResult
    {
        public string Crew { get; set; }
        public int CoilCount { get; set; }
        public decimal TotalWeight { get; set; }
        public float YieldRate { get; set; }
    }
}