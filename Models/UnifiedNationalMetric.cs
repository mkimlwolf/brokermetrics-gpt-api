using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace BrokerMetrics.Gpt.Api.Models
{
    public class UnifiedNationalMetric
    {
        public DateTime? StartDate { get; set; }
        public decimal? MsiCurrentWeek { get; set; }
        public decimal? MsiLastWeek { get; set; }
        public decimal? MsiLastYear { get; set; }
        public decimal? MedianListPriceCurrent { get; set; }
        public decimal? MedianListPriceLastWeek { get; set; }
        public decimal? MedianListPriceLastYear { get; set; }
        public decimal? MedianSalePriceCurrent { get; set; }
        public decimal? MedianSalePriceLastWeek { get; set; }
        public decimal? MedianSalePriceLastYear { get; set; }
        public decimal? MedianPricePerSqftCurrent { get; set; }
        public decimal? MedianPricePerSqftLastWeek { get; set; }
        public decimal? MedianPricePerSqftLastYear { get; set; }
        public decimal? ActiveListingsCurrentWeek { get; set; }
        public decimal? ActiveListingsLastWeek { get; set; }
        public decimal? ActiveListingsLastYear { get; set; }
        public decimal? UnderContractCurrentWeek { get; set; }
        public decimal? UnderContractLastWeek { get; set; }
        public decimal? UnderContractLastYear { get; set; }
        public decimal? SoldListingsCurrentWeek { get; set; }
        public decimal? SoldListingsLastWeek { get; set; }
        public decimal? SoldListingsLastYear { get; set; }
    }

    }