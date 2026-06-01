using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using TourAgency.DAL.Entities;

namespace BST_25_1_2.Filters
{
    public class RoleAuthorizeAttribute : AuthorizationFilterAttribute
    {
        private readonly UserRole[] _allowedRoles;

        public RoleAuthorizeAttribute(params UserRole[] allowedRoles)
        {
            _allowedRoles = allowedRoles;
        }

        public override void OnAuthorization(HttpActionContext actionContext)
        {
            if (_allowedRoles == null || _allowedRoles.Length == 0)
            {
                return;
            }

            if (!actionContext.Request.Headers.Contains("X-User-Role"))
            {
                actionContext.Response = actionContext.Request.CreateResponse(
                    HttpStatusCode.Forbidden,
                    "Access denied. Header X-User-Role is required.");

                return;
            }

            string roleHeader = actionContext.Request.Headers
                .GetValues("X-User-Role")
                .FirstOrDefault();

            UserRole currentRole;

            if (!Enum.TryParse(roleHeader, true, out currentRole))
            {
                actionContext.Response = actionContext.Request.CreateResponse(
                    HttpStatusCode.Forbidden,
                    "Access denied. Invalid user role.");

                return;
            }

            bool hasAccess = _allowedRoles.Contains(currentRole);

            if (!hasAccess)
            {
                actionContext.Response = actionContext.Request.CreateResponse(
                    HttpStatusCode.Forbidden,
                    "Access denied. You do not have permission for this action.");
            }
        }
    }
}