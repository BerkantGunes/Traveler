
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Mvc;

namespace Traveler.Controllers
{
    public class PdfReportController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult StaticPdfReport()
        {
            string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/pdfreports/" + "file2.pdf");
            var stream = new FileStream(path, FileMode.Create);

            Document document = new Document(PageSize.A4);
            PdfWriter.GetInstance(document,stream);
            document.Open();

            Paragraph paragraph = new Paragraph("Traveler Reservation PDF Reports");

            document.Add(paragraph);
            document.Close();
            return File("/pdfreports/files2.pdf","application/pdf","file2.pdf");
        }
        public IActionResult StaticCustomerReport()
        {
            string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/pdfreports/" + "file1.pdf");
            var stream = new FileStream(path, FileMode.Create);

            Document document = new Document(PageSize.A4);
            PdfWriter.GetInstance(document, stream);
            document.Open();

            PdfPTable pdfPTable = new PdfPTable(3);

            pdfPTable.AddCell("Customer Name");
            pdfPTable.AddCell("Customer Surname");
            pdfPTable.AddCell("Customer Identity Number");

            pdfPTable.AddCell("Eylul");
            pdfPTable.AddCell("Kara");
            pdfPTable.AddCell("11111111111");

            pdfPTable.AddCell("Alexander");
            pdfPTable.AddCell("Great");
            pdfPTable.AddCell("22222222222");

            pdfPTable.AddCell("Faik");
            pdfPTable.AddCell("Selman");
            pdfPTable.AddCell("33333333333");

            document.Add(pdfPTable);

            document.Close();
            return File("/pdfreports/file1.pdf", "application/pdf", "file1.pdf");
        }
    }
}
