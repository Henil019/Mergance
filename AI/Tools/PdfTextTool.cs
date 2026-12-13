using UglyToad.PdfPig;

namespace Mergance.AI.Tools
{
    public class PdfTextTool
    {
        public string ExtractText(string filePath)
        {
            string text = "";

        using (var document = PdfDocument.Open(filePath))
            {
                foreach (var page in document.GetPages())
                {
                    text += page.Text;
                    text += "\n";
                }
            }

            return text;
        }
    }

}
