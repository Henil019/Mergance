using Mergance.AI.Tools;
using Microsoft.AspNetCore.Mvc;

namespace Mergance.Controllers
{
    public class DocumentController : Controller
    {
        public IActionResult Upload()
        {
            return View();
        }

    [HttpPost]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                ViewBag.Error = "Please select a file.";
                return View();
            }

            string folderPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "Documents"
            );

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            string fileName = Path.GetFileName(file.FileName);

            string filePath = Path.Combine(
                folderPath,
                fileName
            );

            using (var stream = new FileStream(
                filePath,
                FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            ViewBag.Message = "Document uploaded successfully.";

            return View();
        }
        public IActionResult TestPdf()
        {
            string filePath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "Documents",
            "Microsoft Corporation.pdf"
            );

    var pdfTool = new PdfTextTool();

                string text =
                    pdfTool.ExtractText(filePath);

                var chunkTool = new TextChunkTool();

                var chunks =
                    chunkTool.CreateChunks(text);

                string result = "";

                for (int i = 0; i < chunks.Count; i++)
                {
                result +=
                    $"--- CHUNK {i + 1} ---\n\n";

                result += chunks[i];

                result += "\n\n";
            }

            return Content(result);

}


    }

}
