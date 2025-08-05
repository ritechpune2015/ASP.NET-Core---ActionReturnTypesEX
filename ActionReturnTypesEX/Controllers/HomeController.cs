using Microsoft.AspNetCore.Mvc;

namespace ActionReturnTypesEX.Controllers
{
	public class HomeController:Controller
	{
		public string Index()
		{
			return "Index Action Called!";
		}

		public IActionResult GetJson1()
		{
			var e = new { EmpID = 1, EmpName = "Sunil", Address = "Nigdi", EmailID = "Sunil@hotmail.com" };
			return Json(e);
		}

		public RedirectResult GoToRITECH()
		{
			return Redirect("https://ritechpune.com");
		}

		public JsonResult GetJson()
		{
			var v = new { ProdutID = 1, ProductName = "Mouse", MfgName = "Logitech", Price = 450 };

			return Json(v);
		}

		public FileResult GetFile()
		{
			return File("~/StyleSheet.css", "text/css");
		}
		public ContentResult GetContent()
		{
			string str = "<script type='text/javascript'>alert('Hello');</script>";
			return Content(str,"text/javascript");
		}
		public EmptyResult GteEmpty()
		{
			//return new EmptyResult();
			return null;
		}
		public RedirectToActionResult GoToSample()
		{
			//		return RedirectToAction("Sample"); //current controller 
			//	return RedirectToAction("Index", "ABC");
			return RedirectToAction("Index", "ABC", new { id = "Sunil", str = "Amol" });
		}
		public string Sample()
		{
			return "Sample Action Called!";
		}
	}
}
