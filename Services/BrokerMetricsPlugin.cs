using BrokerMetrics.Gpt.Api.Db;
using BrokerMetrics.Gpt.Api.Models;
using LoneWolf.Api.Client;
using LoneWolf.Api.Client.Enums;
using LoneWolf.Models.Authentication.User;
using Microsoft.SemanticKernel;
using System.ComponentModel;
using System.Text.Json;

namespace BrokerMetrics.Gpt.Api.Services
{
    public class BrokerMetricsPlugin
    {
        //private readonly IChatContext _chatContext;
        //public BrokerMetricsPlugin(IChatContext chatContext) 
        //{
        //    _chatContext = chatContext;
        //}


        private IApiClient _client;
        public BrokerMetricsPlugin(IApiClient client)
        {
            _client = client;
        }


        [KernelFunction("get_aggregate_metrics")]
        [Description("Return totals (e.g. closed listings, new listings) for a given agent(s), zip code(s), and date range.")]
        public async Task<string> GetAggregateMetrics(string[]? agentIds, string[]? zip_codes, DateTime start_date, DateTime end_date)
        {
            await Task.Delay(TimeSpan.FromSeconds(3));
            return $"aggregate metrics between {start_date.ToString()} and {end_date.ToString()}";
        }

        [KernelFunction("get_transaction_details")]
        [Description("Return drill‑down transaction rows for filters (agent, zip, date range).")]
        public async Task<string> GetTransactionDetails(string? agentId, string? zip_code, DateTime start_date, DateTime end_date)
        {
            await Task.Delay(TimeSpan.FromSeconds(3));
            return $"transacation details between {start_date.ToString()} and {end_date.ToString()}";
        }

        [KernelFunction("get_agent_coverage")]
        [Description("Return agent coverage data for filters (agent, zip, date range).")]
        public async Task<AgentCoverage[]?> GetAgentCoverage(string agent_id, string mls_id, string? area_type, string? status_code, DateTime start_date, DateTime end_date)
        {
            var request = new ApiRequest($"/v1/mls/{mls_id}/agent/{agent_id}/coverage", LoneWolf.Api.Client.Enums.HttpMethod.Get);
            var response = await _client.ExecuteRequestAsync<AgentCoverage[]>("brokermetrics", request);
            if (response.Success)
            {
                var d = response.ContentAsString;
                var c = JsonSerializer.Deserialize<AgentCoverage[]>(d);
                return response.Content;
            }
            else
            {
                Console.WriteLine(response.ErrorContent);
                return null;
            }
        }

        [KernelFunction("get_agent_coverage")]
        [Description("Return agent coverage data for filters (agent, zip, date range).")]
        public async Task<AgentProduction[]?> GetAgentProduction(string agent_id, string mls_id, string? area_type, string? status_code, DateTime start_date, DateTime end_date)
        {
            var request = new ApiRequest($"/v1/mls/{mls_id}/agent/{agent_id}/coverage", LoneWolf.Api.Client.Enums.HttpMethod.Get);
            var response = await _client.ExecuteRequestAsync<AgentCoverage[]>("brokermetrics", request);
            if (response.Success)
            {
                var d = response.ContentAsString;
                var c = JsonSerializer.Deserialize<AgentProduction[]>(d);
                return response.Content;
            }
            else
            {
                Console.WriteLine(response.ErrorContent);
                return null;
            }
        }
    }
}
