namespace IntegrationServicePOC.Services
{
    public interface IIicsClient
    {
        Task<bool> SendMemberDataAsync(string memberId, string firstName, string lastName);
    }

    public class IicsClient : IIicsClient
    {
        private readonly HttpClient httpClient;
        private readonly ILogger<IicsClient> logger;

        public IicsClient(HttpClient httpClient, ILogger<IicsClient> logger)
        {
            this.httpClient = httpClient;
            this.logger = logger;
        }

        public async Task<bool> SendMemberDataAsync(string memberId, string firstName, string lastName)
        {
            try
            {
                logger.LogInformation("Sending member data to IICS for MemberId: {MemberId}", memberId);

                // Simulate failure for testing
                if (memberId.Equals("FAIL", StringComparison.OrdinalIgnoreCase))
                {
                    logger.LogWarning("Simulating IICS failure for MemberId: {MemberId}", memberId);
                    return false;
                }

                var payload = new
                {
                    memberId,
                    firstName,
                    lastName,
                    timestamp = DateTime.UtcNow
                };

                var response = await httpClient.PostAsJsonAsync("https://jsonplaceholder.typicode.com/posts", payload);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    logger.LogInformation("Successfully sent member data to IICS for MemberId: {MemberId}. Response: {Response}",
                        memberId, responseContent);
                    return true;
                }
                else
                {
                    logger.LogError("Failed to send member data to IICS for MemberId: {MemberId}. Status: {StatusCode}",
                        memberId, response.StatusCode);
                    return false;
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Exception occurred while sending member data to IICS for MemberId: {MemberId}", memberId);
                return false;
            }
        }
    }
}