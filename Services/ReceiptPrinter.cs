using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.draw;
using PdfiumViewer;
using System;
using System.Data.SQLite;
using System.Drawing.Printing;
using System.IO;
using Swift_Bill.Data;
using System.Windows.Forms;
using System.Collections.Generic;

namespace Swift_Bill.Services
{
    using iTextSharp.text;
    using iTextSharp.text.pdf;

    public class HeaderFooterEvent : PdfPageEventHelper
    {
        public override void OnEndPage(PdfWriter writer, Document document)
        {
            // 1. Create a table with 1 column
            PdfPTable headerTable = new PdfPTable(1);
            headerTable.TotalWidth = document.Right - document.Left; // Width of the usable page
            headerTable.LockedWidth = true; // Required when using TotalWidth
            Font normal1 = FontFactory.GetFont("Arial", 8, Font.NORMAL);
            // 2. Add lines as cells
            Phrase phone1 = new Phrase("Ph: 855 586 6801\n984 815 2469");
            phone1.Font = normal1;

            PdfPCell cell1 = new PdfPCell(phone1);
            cell1.Border = Rectangle.NO_BORDER;
            cell1.HorizontalAlignment = Element.ALIGN_RIGHT;
            headerTable.AddCell(cell1);

            PdfPCell cell2 = new PdfPCell(new Phrase(" "));
            cell2.Border = Rectangle.NO_BORDER;
            cell2.HorizontalAlignment = Element.ALIGN_CENTER;
            headerTable.AddCell(cell2);

            //PdfPCell cell3 = new PdfPCell(new Phrase("Third Line: Phone Number"));
            //cell3.Border = Rectangle.NO_BORDER;
            //cell3.HorizontalAlignment = Element.ALIGN_CENTER;
            //headerTable.AddCell(cell3);

            // 3. Write the table at the top margin
            // WriteSelectedRows(startRow, endRow, xPos, yPos, canvas)
            // Using document.Top + (tableHeight) ensures it grows DOWNWARD into the margin
            headerTable.WriteSelectedRows(0, -1, document.Left, document.Top + headerTable.TotalHeight, writer.DirectContent);
        }
    }
    public static class ReceiptPrinter
    {
        //app ppath
       
            public static string TempFolder
            {
                get
                {
                    string path = Path.Combine(
                        Environment.GetFolderPath(
                            Environment.SpecialFolder.CommonApplicationData
                        ),
                        "SwiftBill",
                        "Temp"
                    );

                    if (!Directory.Exists(path))
                        Directory.CreateDirectory(path);

                    return path;
                }
            }
        
        // ================= GENERATE PDF =================
        public static string Generate(int billId, string paper = "POS")
        {
            
            string folder = TempFolder;
            string shopName = Custom.Globals.shopName;

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            string filePath = Path.Combine(folder, $"bill_{billId}_{DateTime.Now.Ticks}.pdf");

            using (var conn = DbConfig.GetConnection())
            {
                // ================= HEADER =================
                var headerCmd = new SQLiteCommand(@"
            SELECT 
                b.bill_no, 
                b.bill_date, 
                b.total_amount, 
                b.total_tax, 
                b.discount,
                b.phone_no,
                b.customer_name
            FROM sale_bills b
            WHERE b.id = @id
        ", conn);

                headerCmd.Parameters.AddWithValue("@id", billId);

                var reader = headerCmd.ExecuteReader();

                if (!reader.Read())
                    throw new Exception("Bill not found");

                string billNo = reader["bill_no"]?.ToString() ?? "";
                string dateStr = "";

                dateStr = reader["bill_date"]?.ToString() ?? "";
                
                //int dateIndex = reader.GetOrdinal("bill_date");

                //if (!reader.IsDBNull(dateIndex))
                //{
                //    object raw = reader.GetValue(dateIndex);

                //    dateStr = raw.ToString();
                //}
                string phoneNo = reader["phone_no"]?.ToString() ?? "";
                string customerName = reader["customer_name"]?.ToString() ?? "";
                double total = reader["total_amount"] != DBNull.Value ? Convert.ToDouble(reader["total_amount"]) : 0;
                double tax = reader["total_tax"] != DBNull.Value ? Convert.ToDouble(reader["total_tax"]) : 0;
                double discount = reader["discount"] != DBNull.Value ? Convert.ToDouble(reader["discount"]) : 0;

                reader.Close();

                // ================= SAFE DATE PARSE =================
                DateTime dt;

                if (!DateTime.TryParse(dateStr, out dt))
                {
                    string[] formats = {
                "yyyy-MM-dd HH:mm:ss",
                "yyyy-MM-dd",
                "yyyy-MM-ddTHH:mm:ss",
                "yyyy-MM-dd HH:mm:ss.fff",
                "yyyy-MM-dd HH:mm:ss.ffffff"
            };

                    if (!DateTime.TryParseExact(
                        dateStr,
                        formats,
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None,
                        out dt))
                    {
                        dt = DateTime.Now; // fallback
                    }
                }
                string billDateDisplay =    dt.ToString("dd-MMM-yyyy hh:mm tt");
                // ================= SETTINGS =================
                string shop = "", address = "", gst = "";
                string greet = "", wishes = "", offers = "", advt = "";

                using (var cmd = new SQLiteCommand("SELECT * FROM settings LIMIT 1", conn))
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        shop = r["shopname"]?.ToString() ?? "";
                        address = r["address"]?.ToString() ?? "";
                        gst = r["gstno"]?.ToString() ?? "";
                       
                        greet = r["greeting_text"]?.ToString() ?? "";
                        wishes = r["wishes"]?.ToString() ?? "";
                        offers = r["offers"]?.ToString() ?? "";
                        advt = r["advt_text"]?.ToString() ?? "";
                    }
                }

                // ================= PAGE =================
                Rectangle pageSize = paper == "POS"
                    ? new Rectangle(226f, 800f)
                    : PageSize.A4;

                Document doc = new Document(pageSize, 10, 10, 40, 10);
                //PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream("Output.pdf", FileMode.Create));

                using (var fs = new FileStream(filePath, FileMode.Create))
                {
                    PdfWriter writer= PdfWriter.GetInstance(doc, fs);
                    writer.PageEvent = new HeaderFooterEvent();
                    doc.Open();

                    // ================= FONTS =================
                    string baseDir = AppDomain.CurrentDomain.BaseDirectory;

                    string fontPathTitle = Path.Combine(baseDir, "fonts", "MATURASC.ttf");
                    string fontPathRockwellB = Path.Combine(baseDir, "fonts", "ROCKB.ttf");
                    string fontPathRockwell = Path.Combine(baseDir, "fonts", "ROCK.ttf");
                    string fontPathScript = Path.Combine(baseDir, "fonts", "SCRIPTBL.ttf");

                    BaseFont bfTitle = BaseFont.CreateFont(fontPathTitle, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                    BaseFont bfRockwellB = BaseFont.CreateFont(fontPathRockwellB, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                    BaseFont bfRockwell = BaseFont.CreateFont(fontPathRockwell, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                    BaseFont bfScript = BaseFont.CreateFont(fontPathScript, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                    Font normal2 = FontFactory.GetFont("Arial", 9, Font.NORMAL);
                    Font normal2Bold = FontFactory.GetFont("Arial", 9, Font.BOLD);

                    var fontTitle = new Font(bfTitle, 17);
                    var fontHeader = new Font(bfRockwellB, 10);
                    var fontNormal = new Font(bfRockwell, 8);
                    var fontBold = new Font(bfRockwell, 9, Font.BOLD);
                    var fontBoldUnderlined = new Font(bfRockwell, 9, Font.BOLD | Font.UNDERLINE);
                    var fontScript = new Font(bfScript, 10, Font.BOLD);
                    //================== RUPEE FONT ============
                    string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "ARIAL.TTF");
                    BaseFont bf = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                    Font rupeeFont = new Font(bf, 12, Font.BOLD);
                    // ================= HEADER =================
                    doc.Add(new Paragraph(Custom.Globals.shopName, fontTitle) { Alignment = Element.ALIGN_CENTER,SpacingBefore=-20f, SpacingAfter=10f });
                    doc.Add(new Paragraph(address, normal2) { Alignment = Element.ALIGN_CENTER,SpacingAfter=5f });
                    doc.Add(new Paragraph($"GST: {Custom.Globals.gstNo}", normal2Bold) { Alignment = Element.ALIGN_CENTER , SpacingAfter=10f});

                    if (!string.IsNullOrWhiteSpace(greet))
                        doc.Add(new Paragraph(greet, fontNormal) { Alignment = Element.ALIGN_CENTER, SpacingAfter=10f });

                    doc.Add(new LineSeparator());
                    doc.Add(new Paragraph("TAX INVOICE", fontHeader) 
                    { Alignment = Element.ALIGN_CENTER, SpacingAfter = 10f });

                    doc.Add(new LineSeparator());

                    // ================= BILL INFO =================
                    PdfPTable tbl = new PdfPTable(2);
                    tbl.WidthPercentage = 100;
                    tbl.SetWidths(new float[] { 50, 50 });
                    tbl.DefaultCell.Border = Rectangle.NO_BORDER;

                    tbl.AddCell(new Phrase($"Bill No: ", fontBold));
                    tbl.AddCell(new Phrase($"Date: ", fontBold));
                    tbl.AddCell(new Phrase($"{billNo}", fontBold));
                    //tbl.AddCell(new Phrase($"{dt:dd-MMM-yyyy}", fontNormal));
                    tbl.AddCell(new Phrase(billDateDisplay, fontNormal));


                    doc.Add(tbl);
                    //doc.Add(new LineSeparator());

                    // ================= ITEMS =================
                    PdfPTable table = new PdfPTable(5) { SpacingBefore = 10f };
                    table.WidthPercentage = 100;
                    table.SetWidths(new float[] { 10,30, 10, 27,  28 });
                    
                    
                    PdfPCell snTitle = new PdfPCell(new Phrase("SN", fontBold)) { Border = Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER };
                    table.AddCell(snTitle);

                    PdfPCell descTitle = new PdfPCell(new Phrase("Description", fontBold)) { Border = Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER };
                    table.AddCell(descTitle) ;

                    PdfPCell qtyTitle = new PdfPCell(new Phrase("Qty", fontBold)) { Border = Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER };
                    table.AddCell(qtyTitle);

                    //table.AddCell(new Phrase("Qty", fontBold));

                    PdfPCell rateTitle = new PdfPCell(new Phrase("Rate", fontBold)) { Border = Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER };
                    table.AddCell(rateTitle);

                    //table.AddCell(new Phrase("Rate", fontBold));
                    //table.AddCell(new Phrase("HSN", fontBold));
                    PdfPCell amtTitle = new PdfPCell(new Phrase("Amount", fontBold)) { Border = Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER };
                    table.AddCell(amtTitle);

                    //table.AddCell(new Phrase("Amt", fontBold));
                    

                    var itemCmd = new SQLiteCommand(@"
                SELECT
    p.description,
    u.description AS uom,
    d.qty,
    d.unit_rate,
    d.total_amount,
    d.gst_percent,
    d.gst_amount

FROM sale_bill_details d

INNER JOIN products p
    ON p.id = d.product_id

LEFT JOIN uoms u
    ON u.id = p.uom_id

WHERE d.sale_bill_id = @id", conn);

                    itemCmd.Parameters.AddWithValue("@id", billId);

                    var r2 = itemCmd.ExecuteReader();
                    int i = 1;
                    while (r2.Read())
                    {
                       
                        PdfPCell sno = new PdfPCell( new Phrase(i.ToString(), normal2));
                        sno.Border = Rectangle.NO_BORDER;
                        table.AddCell(sno);
                        //table.AddCell(new Phrase(i.ToString(), normal2));
                        PdfPCell desc = new PdfPCell(new Phrase(r2["description"]?.ToString() ?? "", normal2));
                        desc.Border = Rectangle.NO_BORDER;
                        table.AddCell(desc);

                        PdfPCell qty = new PdfPCell(new Phrase($"{r2["qty"]?.ToString() ?? "0"} {r2["uom"]?.ToString() ?? ""}", normal2)) { Border = Rectangle.NO_BORDER };

                        table.AddCell(qty);

                        PdfPCell unitRate = new PdfPCell(new Phrase(Convert.ToDouble(r2["unit_rate"]).ToString("0.00"), normal2)) { Border = Rectangle.NO_BORDER };
                        table.AddCell(unitRate);
                        //table.AddCell(new Phrase(r2["hsn_code"]?.ToString() ?? "", fontNormal));

                        PdfPCell totalVal = new PdfPCell(new Phrase(Convert.ToDouble(r2["total_amount"]).ToString("0.00"), normal2)) { Border = Rectangle.NO_BORDER };

                        table.AddCell(totalVal);
                        i++;
                    }

                    PdfPCell cellTotalTitle = new PdfPCell(new Phrase("Total:", normal2Bold));
                    cellTotalTitle.Colspan = 4;
                    cellTotalTitle.Border = Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER;
                    PdfPCell cellTotalAmount = new PdfPCell(new Phrase($"{ total:0.00}", normal2Bold));
                    cellTotalAmount.Border = Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER;

                    table.AddCell(cellTotalTitle);
                    table.AddCell(cellTotalAmount);


                    doc.Add(table);

                    // ================= TOTAL =================
                   
                    doc.Add(new Paragraph($"NET PAYABLE \u20B9 {total:0.00}", rupeeFont) { Alignment = Element.ALIGN_CENTER, SpacingAfter=5f, SpacingBefore=5f });
                   


                    doc.Add(new LineSeparator(1f, 100f, BaseColor.LIGHT_GRAY, Element.ALIGN_CENTER, -5f));
                    doc.Add(new Paragraph("GST Breakup Details", fontBold) { Alignment = Element.ALIGN_CENTER } );
                    doc.Add(new LineSeparator(1f, 100f, BaseColor.LIGHT_GRAY, Element.ALIGN_CENTER, -5f));

                    PdfPTable gstTable = new PdfPTable(3) { SpacingBefore = 5f, SpacingAfter = 5f };
                    // ================= GST BREAKUP TABLE =================
                    var gstBreakup = GetGstBreakup(conn, billId);

                    // 3 columns → GST % | Taxable | Tax
                    
                    gstTable.WidthPercentage = 100;
                    gstTable.SpacingBefore = 10f;

                    // column widths
                    gstTable.SetWidths(new float[] { 2f, 4f, 4f });
                    
                    
                    // ===== HEADER =====
                    gstTable.AddCell(new PdfPCell(new Phrase("GST %", fontBoldUnderlined)) { HorizontalAlignment = Element.ALIGN_CENTER, BorderWidth=0 }) ;
                    gstTable.AddCell(new PdfPCell(new Phrase("Taxable Amount", fontBoldUnderlined) ) { HorizontalAlignment = Element.ALIGN_CENTER, BorderWidth = 0 });
                    gstTable.AddCell(new PdfPCell(new Phrase("Tax Amount", fontBoldUnderlined)) { HorizontalAlignment = Element.ALIGN_CENTER, BorderWidth = 0 });

                    // ===== DATA =====
                    foreach (var g in gstBreakup)
                    {
                        gstTable.AddCell(new PdfPCell(new Phrase($"{g.gst}%", fontNormal) )
                        { HorizontalAlignment = Element.ALIGN_CENTER, BorderWidth=0});

                        gstTable.AddCell(new PdfPCell(new Phrase(g.taxable.ToString("0.00"), fontNormal))
                        { HorizontalAlignment = Element.ALIGN_RIGHT, BorderWidth = 0, PaddingRight = 30f });

                        gstTable.AddCell(new PdfPCell(new Phrase(g.tax.ToString("0.00"), fontNormal))
                        { HorizontalAlignment = Element.ALIGN_RIGHT, BorderWidth = 0, PaddingRight = 30f });
                    }

                    // ===== ADD TABLE =====
                    doc.Add(gstTable);

                    // ================= SEPARATOR =================
                    doc.Add(new LineSeparator(1f, 100, BaseColor.LIGHT_GRAY, Element.ALIGN_CENTER, 0F));

                    // ================= CUSTOMER INFO (LOW EMPHASIS) =================
                    Font fontSmall = FontFactory.GetFont(FontFactory.HELVETICA, 8,Font.UNDERLINE | Font.BOLD);
                    doc.Add(new Paragraph($"Customer: {customerName}", fontSmall));
                    doc.Add(new Paragraph($"Phone: {phoneNo}", fontSmall) { SpacingAfter = 6f });
                    //==========ADD NO EXCHANGE 
                    PdfPTable noExchange = new PdfPTable(1);
                    noExchange.WidthPercentage = 80;
                    noExchange.HorizontalAlignment = Element.ALIGN_CENTER;
                    PdfPCell noExchangeCell= new PdfPCell(new Phrase("NO EXCHANGE - NO GUARANTEE", FontFactory.GetFont(FontFactory.COURIER, 9,Font.BOLD)))
                    {
                        
                        Padding = 4f,
                        HorizontalAlignment = Element.ALIGN_CENTER,
                        Border = Rectangle.BOX
                    };

                    noExchange.AddCell(noExchangeCell);
                    noExchange.SpacingBefore = 6f;
                    noExchange.SpacingAfter = 6f;

                    doc.Add(noExchange);
                    //==============
                    // ================= WISHES (HIGH EMPHASIS) =================
                    if (!string.IsNullOrWhiteSpace(wishes))
                    {
                        Font wishFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11, BaseColor.DARK_GRAY);

                        Paragraph wishBlock = new Paragraph
                        {
                            Alignment = Element.ALIGN_CENTER,
                            SpacingBefore = 8f,
                            SpacingAfter = 6f
                        };
                        
                        wishBlock.Add(new Chunk(wishes, fontScript));
                        wishBlock.Add(new Chunk("\nThank You!", wishFont));
                       

                        doc.Add(wishBlock);
                    }

                    // ================= OFFERS (HIGHLIGHTED BOX) =================
                    if (!string.IsNullOrWhiteSpace(offers))
                    {
                        PdfPTable offerTable = new PdfPTable(1);
                        offerTable.WidthPercentage = 100;

                        PdfPCell offerCell = new PdfPCell(new Phrase(offers, fontBold))
                        {
                            BackgroundColor = new BaseColor(255, 250, 200), // light yellow
                            Padding = 6f,
                            HorizontalAlignment = Element.ALIGN_CENTER,
                            Border = Rectangle.BOX
                        };

                        offerTable.AddCell(offerCell);
                        offerTable.SpacingBefore = 6f;
                        offerTable.SpacingAfter = 6f;

                        doc.Add(offerTable);
                    }

                    // ================= ADVERTISEMENT (LOW PRIORITY) =================
                    if (!string.IsNullOrWhiteSpace(advt))
                    {
                        Font advFont = FontFactory.GetFont(FontFactory.HELVETICA_OBLIQUE, 8, BaseColor.GRAY);

                        Paragraph advBlock = new Paragraph(advt, advFont)
                        {
                            Alignment = Element.ALIGN_CENTER,
                            SpacingBefore = 4f
                        };

                        doc.Add(advBlock);
                    }

                    doc.Add(new Paragraph(".") { SpacingBefore = 20f });
                    doc.Close();
                }
            }

            return filePath;
        }
        // ================= PRINT =================
        public static void Print(string filePath)
        {
            using (var doc = PdfiumViewer.PdfDocument.Load(filePath))
            {
                var printDoc = doc.CreatePrintDocument();

                // Silent printing (important for POS)
                printDoc.PrintController = new StandardPrintController();
                
                Application.OpenForms[0].Invoke(new Action(() =>
                {
                    printDoc.Print();
                }));
            }
        }

        // ================= PREVIEW =================
        public static void Preview(string filePath)
        {
            var form = new Form
            {
                Width = 400,
                Height = 600,
                Text = "Preview"
            };

            var viewer = new PdfViewer
            {
                Dock = DockStyle.Fill,
                Document = PdfiumViewer.PdfDocument.Load(filePath),
                ZoomMode = PdfViewerZoomMode.FitWidth,
            };

            form.Controls.Add(viewer);
            //======== CLEANUP
            form.FormClosed += (s, e) =>
            {
                try
                {
                    viewer.Document?.Dispose();
                    viewer.Dispose();
                    form.Dispose();
                }
                catch { }
            };
            //======================
            Application.OpenForms[0].Invoke(new Action(() =>
            {
                form.ShowDialog();
            }));
        }

        //================== GST BREAKUP =============
        public static List<dynamic> GetGstBreakup(SQLiteConnection conn, int billId)
        {
            var list = new List<dynamic>();

            using (var cmd = new SQLiteCommand(@"
        SELECT 
            gst_percent,
            SUM(total_amount) AS total_inclusive,
            SUM(gst_amount) AS tax_amount
        FROM sale_bill_details
        WHERE sale_bill_id = @id
        GROUP BY gst_percent
        ORDER BY gst_percent
    ", conn))
            {
                cmd.Parameters.AddWithValue("@id", billId);

                var r = cmd.ExecuteReader();

                while (r.Read())
                {
                    double totalIncl = Convert.ToDouble(r["total_inclusive"]);
                    double tax = Convert.ToDouble(r["tax_amount"]);

                    double taxable = totalIncl - tax; // 🔥 base amount

                    list.Add(new
                    {
                        gst = Convert.ToDouble(r["gst_percent"]),
                        taxable = taxable,
                        tax = tax
                    });
                }
            }

            return list;
        }
    }
}