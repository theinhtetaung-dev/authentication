using Authentication.API_KEY.Data;
using System.Linq;

namespace Authentication.API_KEY.Services
{
    public class ApiKeyService
    {
        public bool IsValid(string apiKey)
        {
            if (string.IsNullOrWhiteSpace(apiKey)) return false;
            return FakeDatabase.ApiKeys.Any(x => x == apiKey);
        }
    }
}
