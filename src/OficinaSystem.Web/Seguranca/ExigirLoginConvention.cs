using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.AspNetCore.Mvc.Authorization;

namespace OficinaSystem.Web.Seguranca;

// Exige login (cookie) em todos os controllers do site.
// Os controllers da API ([ApiController]) ficam de fora: eles usam token JWT.
public class ExigirLoginConvention : IControllerModelConvention
{
    private static readonly AuthorizationPolicy Politica = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();

    public void Apply(ControllerModel controller)
    {
        if (controller.Attributes.OfType<ApiControllerAttribute>().Any())
            return;

        controller.Filters.Add(new AuthorizeFilter(Politica));
    }
}
