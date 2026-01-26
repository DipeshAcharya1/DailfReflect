using DailyReflect.Components.Models;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace DailyReflect.Components.Services
{
    public class ExportService
    {
        /// <summary>
        /// Exports a list of journal entries to a PDF at the given file path.
        /// Returns the file path if successful, otherwise empty string.
        /// </summary>
        public Task<string> ExportJournalsToPDF(List<JournalEntry> entries, string filePath)
        {
            if (entries == null || !entries.Any())
                return Task.FromResult(string.Empty);

            var pdf = new PdfDocument();

            foreach (var entry in entries)
            {
                var page = pdf.AddPage();
                var gfx = XGraphics.FromPdfPage(page);
                var font = new XFont("Arial", 12);
                int yPoint = 40;

                gfx.DrawString(entry.Title, new XFont("Arial", 16, XFontStyle.Bold), XBrushes.Black,
                    new XRect(40, yPoint, page.Width - 80, page.Height), XStringFormats.TopLeft);
                yPoint += 30;

                gfx.DrawString(entry.Date.ToString("dd MMM yyyy"), font, XBrushes.Gray,
                    new XRect(40, yPoint, page.Width - 80, page.Height), XStringFormats.TopLeft);
                yPoint += 25;

                gfx.DrawString(entry.Description, font, XBrushes.Black,
                    new XRect(40, yPoint, page.Width - 80, page.Height - yPoint), XStringFormats.TopLeft);
                yPoint += 20;

                gfx.DrawString("Moods: " + entry.PrimaryMood +
                    (string.IsNullOrEmpty(entry.SecondaryMood) ? "" : ", " + entry.SecondaryMood),
                    font, XBrushes.Blue, new XRect(40, yPoint, page.Width - 80, page.Height), XStringFormats.TopLeft);
                yPoint += 20;

                if (entry.Tags?.Any() == true)
                    gfx.DrawString("Tags: " + string.Join(", ", entry.Tags), font, XBrushes.Green,
                        new XRect(40, yPoint, page.Width - 80, page.Height), XStringFormats.TopLeft);
            }

            pdf.Save(filePath);

            return Task.FromResult(filePath);
        }
    }
}
