using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using OficinaSystem.Application.Common;
using OficinaSystem.Domain.Common;

namespace OficinaSystem.Web.Seguranca;

// Converte as exceções da camada de aplicação em respostas amigáveis:
//   - NaoEncontrado  → página 404
//   - AcessoNegado   → página de acesso negado
//   - RegraNegocio   → volta para a página anterior com a mensagem de erro
public class ExcecoesAplicacaoFilter : IExceptionFilter
{
    private readonly ITempDataDictionaryFactory _tempDataFactory;

    public ExcecoesAplicacaoFilter(ITempDataDictionaryFactory tempDataFactory)
    {
        _tempDataFactory = tempDataFactory;
    }

    public void OnException(ExceptionContext context)
    {
        // API (aplicativo mobile): responde em JSON com a mensagem
        if (context.ActionDescriptor.EndpointMetadata.OfType<ApiControllerAttribute>().Any())
        {
            var status = context.Exception switch
            {
                NaoEncontradoException => StatusCodes.Status404NotFound,
                AcessoNegadoException => StatusCodes.Status403Forbidden,
                RegraNegocioException => StatusCodes.Status400BadRequest,
                _ => 0
            };

            if (status != 0)
            {
                context.Result = new ObjectResult(new Contracts.ErroDto(context.Exception.Message)) { StatusCode = status };
                context.ExceptionHandled = true;
            }
            return;
        }

        switch (context.Exception)
        {
            case NaoEncontradoException:
                context.Result = new NotFoundResult();
                context.ExceptionHandled = true;
                break;

            case AcessoNegadoException:
                context.Result = new ForbidResult();
                context.ExceptionHandled = true;
                break;

            case RegraNegocioException regra:
                _tempDataFactory.GetTempData(context.HttpContext)["Erro"] = regra.Message;
                var anterior = context.HttpContext.Request.Headers.Referer.ToString();
                context.Result = Uri.TryCreate(anterior, UriKind.Absolute, out var uri) && uri.Host == context.HttpContext.Request.Host.Host
                    ? new RedirectResult(uri.PathAndQuery)
                    : new RedirectToActionResult("Index", "Home", null);
                context.ExceptionHandled = true;
                break;
        }
    }
}
