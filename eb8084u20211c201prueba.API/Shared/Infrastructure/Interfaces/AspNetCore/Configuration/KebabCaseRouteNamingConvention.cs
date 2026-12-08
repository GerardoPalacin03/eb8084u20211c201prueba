using Microsoft.AspNetCore.Mvc.ApplicationModels;
using eb8084u20211c201prueba.API.Shared.Infrastructure.Interfaces.AspNetCore.Configuration.Extensions;

namespace eb8084u20211c201prueba.API.Shared.Infrastructure.Interfaces.AspNetCore.Configuration;

/// <summary>Writes the controller names of the routes in kebab-case.</summary>
/// <remarks>APELLIDOS_NOMBRES</remarks>
public class KebabCaseRouteNamingConvention : IControllerModelConvention
{
    public void Apply(ControllerModel controller)
    {
        var selectors = controller.Selectors.Concat(controller.Actions.SelectMany(action => action.Selectors));
        foreach (var selector in selectors)
        {
            var route = selector.AttributeRouteModel;
            if (route?.Template is null) continue;
            route.Template = route.Template.Replace("[controller]", controller.ControllerName.ToKebabCase());
        }
    }
}
