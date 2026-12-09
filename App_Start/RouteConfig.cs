using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Routing;
using System.Web.UI;
using Microsoft.AspNet.FriendlyUrls;
using Microsoft.AspNet.FriendlyUrls.Resolvers;

namespace SamsLiquorShop
{
    public static class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            var settings = new FriendlyUrlSettings();
            settings.AutoRedirectMode = RedirectMode.Permanent;
            // Site.Master is responsive and there is no Site.Mobile.Master, so stop
            // FriendlyUrls from switching phones/tablets to a mobile master page.
            routes.EnableFriendlyUrls(settings, new IFriendlyUrlResolver[] { new DesktopOnlyResolver() });
        }

        private class DesktopOnlyResolver : WebFormsFriendlyUrlResolver
        {
            protected override bool TrySetMobileMasterPage(HttpContextBase httpContext, Page page, string mobileSuffix)
            {
                return false;
            }
        }
    }
}
