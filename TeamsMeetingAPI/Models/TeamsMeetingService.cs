using Microsoft.Graph;
using Microsoft.Graph.Models;
using Azure.Identity;

namespace TeamsMeetingAPI.Services
{
    public class TeamsMeetingService
    {
        private readonly IConfiguration _config;
        private GraphServiceClient _graphClient;

        public TeamsMeetingService(IConfiguration config)
        {
            _config = config;
        }

        private GraphServiceClient GetGraphClient()
        {
            if (_graphClient == null)
            {
                var tenantId = _config["AzureAd:TenantId"];
                var clientId = _config["AzureAd:ClientId"];
                var clientSecret = _config["AzureAd:ClientSecret"];

                var scopes = new[] { "https://graph.microsoft.com/.default" };

                var credential = new ClientSecretCredential(
                    tenantId,
                    clientId,
                    clientSecret
                );

                _graphClient = new GraphServiceClient(credential, scopes);
            }

            return _graphClient;
        }

        public async Task<OnlineMeeting> CreateTeamsMeeting(string subject, DateTime start, DateTime end)
        {
            var organizerId = _config["AzureAd:OrganizerUserId"];

            var meeting = new OnlineMeeting
            {
                Subject = subject,
                StartDateTime = start,
                EndDateTime = end
            };

            return await GetGraphClient().Users[organizerId]
                .OnlineMeetings
                .PostAsync(meeting);
        }
    }
}
