using Microsoft.AspNetCore.Mvc;

namespace OficinaSystem.Web.Controllers;

// Base dos controllers: atalhos para as mensagens exibidas pelo partial _Alertas
public abstract class AppController : Controller
{
    protected void Sucesso(string mensagem) => TempData["Sucesso"] = mensagem;

    protected void Erro(string mensagem) => TempData["Erro"] = mensagem;

    protected void Aviso(string mensagem) => TempData["Aviso"] = mensagem;
}
