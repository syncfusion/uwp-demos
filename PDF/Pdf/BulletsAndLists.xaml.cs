#region Copyright Syncfusion Inc. 2001 - 2014
// Copyright Syncfusion Inc. 2001 - 2014. All rights reserved.
// Use of this code is subject to the terms of our license.
// A copy of the current license can be obtained at any time by e-mailing
// licensing@syncfusion.com. Any infringement will be prosecuted under
// applicable laws. 
#endregion
using Syncfusion.Pdf;
using Syncfusion.Pdf.Lists;
using Syncfusion.Pdf.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;
using System.Drawing;
using Windows.Storage.Pickers;
using Windows.Storage;
using Common;
using Windows.UI.Notifications;
using Windows.Data.Xml.Dom;
using Windows.UI;
using System.Reflection;
using Syncfusion.Pdf.Interactive;
using Windows.UI.Popups;
// The Blank Page item template is documented at http://go.microsoft.com/fwlink/?LinkId=234238

namespace EssentialPdf
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class BulletsAndLists : UserControl
    {
        public BulletsAndLists()
        {
            this.InitializeComponent();
            if ((Windows.Foundation.Metadata.ApiInformation.IsTypePresent("Windows.Phone.UI.Input.HardwareButtons")))
            {
                this.grdMain.Margin = new Thickness(10, 10, 10, 10);
                this.grdMain.Padding = new Thickness(10, 0, 10, 0);
            }
        }
        #region Fields
        PdfDocument doc;
        PdfPage page;
        #endregion

        private async void GeneratePDF_Click(object sender, RoutedEventArgs e)
        {
            //Create a new instance of PdfDocument class.
            doc = new PdfDocument();
            //Apply 40pt margin on all sides of the page.
            doc.PageSettings.Margins.All = 40;
            //Add a new page to the document.
            page = doc.Pages.Add();
            PdfGraphics graphics = page.Graphics;
            float width = graphics.ClientSize.Width;
            float height = graphics.ClientSize.Height;

            //Fonts
            PdfFont titleFont = new PdfStandardFont(PdfFontFamily.Helvetica, 20, PdfFontStyle.Bold);
            PdfFont subtitleFont = new PdfStandardFont(PdfFontFamily.Helvetica, 10, PdfFontStyle.Regular);
            PdfFont sectionFont = new PdfStandardFont(PdfFontFamily.Helvetica, 12, PdfFontStyle.Bold);
            PdfFont listFont = new PdfStandardFont(PdfFontFamily.Helvetica, 10, PdfFontStyle.Regular);
            PdfFont nestedFont = new PdfStandardFont(PdfFontFamily.Helvetica, 9, PdfFontStyle.Italic);
            PdfFont badgeFont = new PdfStandardFont(PdfFontFamily.Helvetica, 8, PdfFontStyle.Bold);
            PdfFont footerFont = new PdfStandardFont(PdfFontFamily.Helvetica, 8, PdfFontStyle.Italic);

            //Brushes and pens
            PdfBrush white = new PdfSolidBrush(new PdfColor(255, 255, 255));
            PdfBrush blackBrush = new PdfSolidBrush(new PdfColor(0, 0, 0));
            PdfBrush darkBlue = new PdfSolidBrush(new PdfColor(24, 74, 124));
            PdfBrush teal = new PdfSolidBrush(new PdfColor(0, 121, 107));
            PdfBrush darkGray = new PdfSolidBrush(new PdfColor(55, 55, 55));
            PdfBrush pageBackground = new PdfSolidBrush(new PdfColor(248, 251, 250));
            PdfBrush headerBackground = new PdfSolidBrush(new PdfColor(19, 78, 94));
            PdfBrush lightTeal = new PdfSolidBrush(new PdfColor(223, 242, 239));
            PdfBrush paleBlue = new PdfSolidBrush(new PdfColor(230, 240, 248));
            PdfBrush footerBackground = new PdfSolidBrush(new PdfColor(231, 243, 241));
            PdfBrush decorativeTeal = new PdfSolidBrush(new PdfColor(26, 148, 132));
            PdfBrush decorativeBlue = new PdfSolidBrush(new PdfColor(54, 116, 166));
            PdfPen borderPen = new PdfPen(new PdfColor(195, 219, 216), 0.75f);
            PdfPen badgePen = new PdfPen(new PdfColor(0, 121, 107), 0.5f);

            //Brochure background and decorative elements
            graphics.DrawRectangle(pageBackground, new RectangleF(0, 0, width, height));
            graphics.DrawRectangle(headerBackground, new RectangleF(0, 0, width, 100));
            graphics.DrawRectangle(decorativeTeal, new RectangleF(0, 100, 8, height - 100));
            graphics.DrawEllipse(decorativeTeal, new RectangleF(width - 88, -28, 112, 112));
            graphics.DrawEllipse(decorativeBlue, new RectangleF(width - 51, 48, 46, 46));
            graphics.DrawEllipse(lightTeal, new RectangleF(width - 112, 63, 21, 21));
            graphics.DrawRectangle(decorativeTeal, new RectangleF(8, 100, width - 8, 4));

            //Header content
            graphics.DrawString("SMART TRAVEL PLANNER", titleFont, white, new RectangleF(28, 22, width - 155, 28));
            graphics.DrawString("Plan with confidence. Pack with purpose. Travel responsibly.", subtitleFont, lightTeal, new RectangleF(29, 58, width - 175, 20));

            PdfStringFormat format = new PdfStringFormat();
            format.LineSpacing = 4f;
            float sectionGap = 10;
            float headingHeight = 24;

            //Draws a section heading with a numbered badge.
            Action<string, string, float, PdfBrush> drawHeading = (number, title, y, background) =>
            {
                DrawRoundedRectangle(graphics, new RectangleF(25, y, width - 50, headingHeight), 5, borderPen, background);
                DrawRoundedRectangle(graphics, new RectangleF(30, y + 4, 28, 16), 4, badgePen, teal);
                graphics.DrawString(number, badgeFont, white, new RectangleF(37, y + 7, 17, 10));
                graphics.DrawString(title, sectionFont, darkBlue, new RectangleF(67, y + 5, width - 70 - 45, 16));
            };

            float currentY = 120;

            //Section 1: ordered list
            drawHeading("01", "Before You Travel", currentY, paleBlue);
            currentY += headingHeight + 8;
            PdfOrderedList preparation = new PdfOrderedList();
            preparation.Font = listFont;
            preparation.StringFormat = format;
            preparation.Marker.Brush = blackBrush;
            preparation.Marker.Style = PdfNumberStyle.Numeric;
            preparation.Brush = blackBrush;
            preparation.Indent = 15;
            preparation.TextIndent = 10;
            preparation.Items.Add("Choose the destination and confirm the travel dates.");
            preparation.Items.Add("Prepare a realistic budget for transport, accommodation, food, and activities.");
            preparation.Items.Add("Book transportation and accommodation in advance.");
            preparation.Items.Add("Verify identification documents, permits, and destination requirements.");
            preparation.Items.Add("Create a flexible itinerary and share it with a trusted contact.");
            PdfLayoutResult result = preparation.Draw(page, new RectangleF(42, currentY, width - 72, height - currentY));
            currentY = result.Bounds.Y + result.Bounds.Height + sectionGap;

            //Section 2: nested unordered lists
            drawHeading("02", "Packing Essentials", currentY, lightTeal);
            currentY += headingHeight + 8;
            PdfUnorderedList packing = new PdfUnorderedList();
            packing.Font = listFont;
            packing.StringFormat = format;
            packing.Marker.Style = PdfUnorderedMarkerStyle.Disk;
            packing.Marker.Brush = blackBrush;
            packing.Brush = blackBrush;
            packing.Indent = 15;
            packing.TextIndent = 10;
            packing.Items.Add("Travel documents");
            packing.Items.Add("Clothing and personal items");
            packing.Items.Add("Technology and accessories");
            string[][] packingItems =
            {
                new[] { "Passport, identification card, and required permits", "Transportation and accommodation confirmations", "Emergency contacts and travel insurance details" },
                new[] { "Weather-appropriate and comfortable clothing", "Reusable water bottle and personal care essentials", "Compact first-aid supplies and required medication" },
                new[] { "Mobile phone, charger, and portable power bank", "Universal travel adapter and charging cables", "Offline maps, digital tickets, and document backups" }
            };
            for (int i = 0; i < packingItems.Length; i++)
            {
                PdfUnorderedList subList = new PdfUnorderedList();
                subList.Font = nestedFont;
                subList.StringFormat = format;
                subList.Marker.Style = PdfUnorderedMarkerStyle.Circle;
                subList.Marker.Brush = darkGray;
                subList.Brush = darkGray;
                subList.Indent = 22;
                subList.TextIndent = 10;
                foreach (string item in packingItems[i])
                    subList.Items.Add(item);
                packing.Items[i].SubList = subList;
            }
            result = packing.Draw(page, new RectangleF(42, currentY, width - 72, height - currentY));
            currentY = result.Bounds.Y + result.Bounds.Height + sectionGap;

            //Section 3: icon-based bullets
            drawHeading("03", "Travel Responsibly", currentY, paleBlue);
            currentY += headingHeight + 8;
            string[] responsibleItems =
            {
                "Support local businesses, guides, markets, and community-based experiences.",
                "Carry reusable essentials and avoid unnecessary single-use items.",
                "Respect local customs, public spaces, wildlife, and natural environments.",
                "Use public transportation, shared mobility, or walking whenever practical."
            };
            //Draw the items with a custom image marker
            Stream markerStream = typeof(BulletsAndLists).GetTypeInfo().Assembly.GetManifestResourceStream("Syncfusion.SampleBrowser.UWP.Pdf.Pdf.Assets.travel-marker.png");
            PdfImage markerImage = new PdfBitmap(markerStream);
            float markerSize = 16;
            float markerX = 46;
            float textX = 70;
            float itemHeight = 25;
            foreach (string item in responsibleItems)
            {
                graphics.DrawImage(markerImage, new RectangleF(markerX, currentY, markerSize, markerSize));
                graphics.DrawString(item, listFont, blackBrush, new RectangleF(textX, currentY, width - textX - 24, itemHeight));
                currentY += itemHeight;
            }

            //Footer
            graphics.DrawRectangle(footerBackground, new RectangleF(8, height - 42, width - 8, 42));
            graphics.DrawRectangle(decorativeTeal, new RectangleF(8, height - 42, width - 8, 1));
            graphics.DrawString("Good planning creates more time for meaningful experiences.", footerFont, darkBlue, new RectangleF(28, height - 27, width - 90, 15));

            MemoryStream stream = new MemoryStream();
            await doc.SaveAsync(stream);
            doc.Close(true);
            Save(stream, "BulletsAndLists.pdf");
        }
       
        //Draws a rectangle with rounded corners
        private static void DrawRoundedRectangle(PdfGraphics graphics, RectangleF bounds, float radius, PdfPen pen, PdfBrush brush)
        {
            float d = radius * 2;
            PdfPath path = new PdfPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            graphics.DrawPath(pen, brush, path);
        }

        async void Save(Stream stream, string filename)
        {

            stream.Position = 0;
            StorageFile stFile;
            if (!(Windows.Foundation.Metadata.ApiInformation.IsTypePresent("Windows.Phone.UI.Input.HardwareButtons")))
            {
                FileSavePicker savePicker = new FileSavePicker();
                savePicker.DefaultFileExtension = ".pdf";
                savePicker.SuggestedFileName = "Sample";
                savePicker.FileTypeChoices.Add("Adobe PDF Document", new List<string>() { ".pdf" });
                stFile = await savePicker.PickSaveFileAsync();
            }
            else
            {
                StorageFolder local = Windows.Storage.ApplicationData.Current.LocalFolder;
                stFile = await local.CreateFileAsync(filename, CreationCollisionOption.ReplaceExisting);
            }

            if (stFile != null)
            {
                Windows.Storage.Streams.IRandomAccessStream fileStream = await stFile.OpenAsync(FileAccessMode.ReadWrite);
                Stream st = fileStream.AsStreamForWrite();
                st.SetLength(0);
                st.Write((stream as MemoryStream).ToArray(), 0, (int)stream.Length);
                st.Flush();
                st.Dispose();
                fileStream.Dispose();
                MessageDialog msgDialog = new MessageDialog("Do you want to view the Document?", "File created.");
                UICommand yesCmd = new UICommand("Yes");
                msgDialog.Commands.Add(yesCmd);
                UICommand noCmd = new UICommand("No");
                msgDialog.Commands.Add(noCmd);
                IUICommand cmd = await msgDialog.ShowAsync();
                if (cmd == yesCmd)
                {
                    // Launch the retrieved file
                    bool success = await Windows.System.Launcher.LaunchFileAsync(stFile);
                }
            }


        }
    }
}
