using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace Swift_Bill.Printing
{
    public static class ReportsPrinter
    {
        public static string Generate(string title, List<string[]> rows, string paper = "POS")
        {
            string folder = Swift_Bill.Services.ReceiptPrinter.TempFolder;
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

            string filePath = Path.Combine(folder, $"report_{DateTime.Now.Ticks}.pdf");

            Rectangle pageSize = paper == "POS"
                ? new Rectangle(226, 800)
                : PageSize.A4;

            Document doc = new Document(pageSize, 10, 10, 10, 10);

            using (var fs = new FileStream(filePath, FileMode.Create))
            {
                PdfWriter.GetInstance(doc, fs);
                doc.Open();

                var fontHeader = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);
                var font = FontFactory.GetFont(FontFactory.HELVETICA, 9);

                doc.Add(new Paragraph(title, fontHeader));
                doc.Add(new Paragraph(" "));

                PdfPTable table = new PdfPTable(rows[0].Length);
                table.WidthPercentage = 100;

                foreach (var cell in rows[0])
                    table.AddCell(new Phrase(cell, fontHeader));

                for (int i = 1; i < rows.Count; i++)
                {
                    foreach (var cell in rows[i])
                        table.AddCell(new Phrase(cell, font));
                }

                doc.Add(table);
                doc.Close();
            }

            return filePath;
        }
    }
}