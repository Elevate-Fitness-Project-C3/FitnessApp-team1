using System.Net.Http.Headers;

namespace TrainingService.Infrastructure.Clients.FitnessProfile
{
        public class ForwardAuthorizationHandler(IHttpContextAccessor accessor) : DelegatingHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                var authHeader = accessor.HttpContext?.Request.Headers.Authorization.ToString();

                if (AuthenticationHeaderValue.TryParse(authHeader, out var header))
                    request.Headers.Authorization = header;

                return base.SendAsync(request, cancellationToken);
            }
        }
    
}