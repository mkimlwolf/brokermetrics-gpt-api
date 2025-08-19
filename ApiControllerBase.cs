using LoneWolf.Common.Api.Configuration;
using LoneWolf.Common.Authentication.Token.Attributes;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;


    [EnableCors(ApiConfiguration.CorsPolicyNameAllowAll)]
    [LwtAuthorize]
    public class ApiControllerBase : ControllerBase
    {
    }
