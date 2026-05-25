using System;

namespace DCS_WebHMI.Application.Contracts.Shared.Dtos
{
    public class CrewStatDto
    {
        public string crew { get; set; }
        public int coilCount { get; set; }
        public decimal totalWeight { get; set; }
        public float yieldRate { get; set; }
    }
}