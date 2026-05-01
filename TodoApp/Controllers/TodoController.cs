using System;
using System.Web.Mvc;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System.IO;

namespace TodoApp.Controllers
{
    public class TodoController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult GetReport(string status)
        {
            ReportDocument rpt = new ReportDocument();

            
            rpt.Load(Server.MapPath("~/Report/TodoReport.rpt"));

            
            if (!string.IsNullOrEmpty(status))
            {
                rpt.SetParameterValue("Status", status);
            }

            
            Stream stream = rpt.ExportToStream(ExportFormatType.PortableDocFormat);
            stream.Seek(0, SeekOrigin.Begin);

            return File(stream, "application/pdf");
        }
    }
}