using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace BrokerMetrics.Gpt.Api.Models
{
    public class AgentProduction
    {
        public DateTime? firstday { get; set; }
        public decimal? listed_units { get; set; }
        public decimal? listed_volume { get; set; }
        public decimal? list_units { get; set; }
        public decimal? list_volume { get; set; }
        public decimal? sell_units { get; set; }
        public decimal? sell_volume { get; set; }
        public decimal? total_units { get; set; }
        public decimal? total_volume { get; set; }
        public decimal? listed_units_prior { get; set; }
        public decimal? listed_volume_prior { get; set; }
        public decimal? list_units_prior { get; set; }
        public decimal? list_volume_prior { get; set; }
        public decimal? sell_units_prior { get; set; }
        public decimal? sell_volume_prior { get; set; }
        public decimal? total_units_prior { get; set; }
        public decimal? total_volume_prior { get; set; }
    }

}