using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace BrokerMetrics.Gpt.Api.Models
{
    public class AgentCoverage
    {
        public int? Rank { get; set; }
        public string? AreaType { get; set; }
        public string? Area { get; set; }
        public decimal? ListUnits { get; set; }
        public decimal? ListVolume { get; set; }
        public decimal? SellUnits { get; set; }
        public decimal? SellVolume { get; set; }
        public decimal? TotalUnits { get; set; }
        public decimal? TotalVolume { get; set; }
        public decimal? TotalUnitsPercent { get; set; }
        public decimal? TotalVolumePercent { get; set; }
    }
}