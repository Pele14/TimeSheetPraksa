using Microsoft.AspNetCore.Http;
namespace Reporting.Infrastructure.Http;

public class ForwardAuthorizationHandler: DelegatingHandler
{
    private readonly IHttpContextAccessor HttpContextAccessor;
    public ForwardAuthorizationHandler(IHttpContextAccessor httpContextAccessor)
    {
        HttpContextAccessor=httpContextAccessor;
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var authorization=HttpContextAccessor.HttpContext?.Request.Headers.Authorization.ToString();
        if(!string.IsNullOrEmpty(authorization))
            request.Headers.TryAddWithoutValidation("Authorization", authorization);

        return base.SendAsync(request, cancellationToken);

    }


}