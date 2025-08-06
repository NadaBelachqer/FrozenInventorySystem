using System.Web;
using System.Web.Mvc;

namespace FrozenInventorySystem
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
            filters.Add(new AuthorizeAttribute() { Roles = "*" }); // Ajoute un filtre d'auth global
        }
    }
}
