using System.Net.Http.Headers;

namespace TrainingService.Infrastructure.Clients.FitnessProfile
{
    public class ForwardAuthorizationHandler(IHttpContextAccessor accessor) : DelegatingHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            //used AuthenticationHeaderValue to set the Authorization header with the Bearer token from the incoming request    
            var auth = accessor.HttpContext?.Request.Headers.Authorization.ToString();

            if (!string.IsNullOrEmpty(auth))
            {
                var token = auth.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)
                    ? auth.Substring("Bearer ".Length)
                    : auth;

                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            return base.SendAsync(request, cancellationToken);
        }
    }
}