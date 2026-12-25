using System.Collections.Specialized;
using System.Reflection;

namespace MiniHttpServer.Framework.Routing;




public static class ArgumentBinder
{
    public static object?[] Bind(ParameterInfo[] parameters, NameValueCollection query, NameValueCollection form)
    {
        object?[] arguments = new object?[parameters.Length];

        for (int i = 0; i < parameters.Length; i++)
        {
            ParameterInfo parameter = parameters[i];
            string? raw = form[parameter.Name!] ?? query[parameter.Name!];

            if (raw == null)
            {
                arguments[i] = null;
                continue;
            }

            try
            {
                arguments[i] = Convert.ChangeType(raw, parameter.ParameterType);
            }
            catch (Exception ex) when (ex is FormatException or InvalidCastException or OverflowException)
            {
                throw new ArgumentBindingException(
                    $"Значение \"{raw}\" параметра \"{parameter.Name}\" нельзя преобразовать к типу {parameter.ParameterType.Name}.");
            }
        }

        return arguments;
    }
}
