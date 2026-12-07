namespace TrainingService.Infrastructure.Clients.FitnessProfile
{
    public class ForwardAuthorizationHandler(IHttpContextAccessor accessor) : DelegatingHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var auth = accessor.HttpContext?.Request.Headers.Authorization.ToString();

            if (!string.IsNullOrEmpty(auth))
                request.Headers.TryAddWithoutValidation("Authorization", auth);

            return base.SendAsync(request, cancellationToken); 
        }
    }
}
