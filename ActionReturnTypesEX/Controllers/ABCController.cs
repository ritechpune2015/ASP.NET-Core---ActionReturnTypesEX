using Microsoft.AspNetCore.Mvc;

namespace ActionReturnTypesEX.Controllers
{
	public class ABCController : Controller
	{
		public string Index(string id,string str)
		{
			//return "ABC Controller Index Action Called!!!";
			return $"id value is:{id} str value is:{str}";
		}
	}
}
