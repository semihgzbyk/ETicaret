using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ETicaret.WebUI.Areas.Admin.Controllers;

[Authorize(Roles = "Admin")]
public abstract class AdminControllerBase : Controller
{
}