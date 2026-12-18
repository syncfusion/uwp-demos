#region Copyright Syncfusion Inc. 2001 - 2014
// Copyright Syncfusion Inc. 2001 - 2014. All rights reserved.
// Use of this code is subject to the terms of our license.
// A copy of the current license can be obtained at any time by e-mailing
// licensing@syncfusion.com. Any infringement will be prosecuted under
// applicable laws. 
#endregion
using Syncfusion.Pdf;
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
using System.Text;
// The Blank Page item template is documented at http://go.microsoft.com/fwlink/?LinkId=234238

namespace EssentialPdf
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class HeadersAndFooters : UserControl
    {
        private sealed class TopicData
        {
            public string Title = "";
            public string Body1 = "";
            public string Body2 = "";
            public string Highlight = "";
            public bool HighlightBold;
        }

        private sealed class SectionData
        {
            public string Badge = "";
            public string Heading = "";
            public string Intro = "";
            public TopicData[] Topics = new TopicData[0];
            public string Checkpoint = "";
        }

        public HeadersAndFooters()
        {
            this.InitializeComponent();
            if ((Windows.Foundation.Metadata.ApiInformation.IsTypePresent("Windows.Phone.UI.Input.HardwareButtons")))
            {
                this.grdMain.Margin = new Thickness(10, 10, 10, 10);
                this.grdMain.Padding = new Thickness(10, 0, 10, 0);
            }
        }      

        private async void GeneratePDF_Click(object sender, RoutedEventArgs e)
        {
            PdfDocument doc = new PdfDocument();
            doc.PageSettings.Margins.All = 40;

            string docTitle = "Effective Work Planning";
            string docSubtitle = "Strategies for Planning, Coordination, and Continuous Improvement";

            AddDocumentHeader(doc, docTitle, docSubtitle);
            AddDocumentFooter(doc, docTitle);

            SectionData[] sections = new SectionData[]
            {
                new SectionData
                {
                    Badge = "SECTION 1",
                    Heading = "Foundations of Effective Work Planning",
                    Intro = "Successful work begins with a clear purpose, realistic expectations, and a shared understanding of the desired result. A strong foundation allows people to make consistent decisions, manage available time, and recognize progress with confidence.",
                    Topics = new TopicData[]
                    {
                        new TopicData
                        {
                            Title = "1. Define Clear Outcomes",
                            Body1 = "Describe the result that should exist when the work is complete. Identify who will use the result, what value the result should provide, and what evidence will confirm successful completion.",
                            Body2 = "Convert broad expectations into measurable statements. A clear outcome should answer three questions: What will be delivered? Who will benefit from it? How will acceptance be determined?",
                            Highlight = "Key principle: Activity should not be confused with progress. Progress is demonstrated by verified results that move the work closer to the agreed outcome.",
                            HighlightBold = true
                        },
                        new TopicData
                        {
                            Title = "2. Understand the Current Situation",
                            Body1 = "Gather available facts, identify constraints, and separate confirmed information from assumptions. Useful inputs may include previous reports, operating data, customer observations, available skills, and known deadlines.",
                            Body2 = "Record unanswered questions and assign an owner to each investigation. Visible uncertainty is easier to manage than an assumption that has silently become part of the plan.",
                            Highlight = "Planning improves when assumptions are reviewed early rather than discovered after important decisions have already been made.",
                            HighlightBold = false
                        },
                        new TopicData
                        {
                            Title = "3. Establish Scope and Boundaries",
                            Body1 = "Define the expected deliverables, intended audience, operating environment, quality requirements, and important exclusions. Clear boundaries help the team focus effort on the agreed outcome.",
                            Body2 = "Review the agreed scope before accepting a new request or changing an existing commitment."
                        }
                    },
                    Checkpoint = "Checkpoint: Confirm the purpose, owner, evidence, boundaries, assumptions, and immediate next action."
                },
                new SectionData
                {
                    Badge = "SECTION 2",
                    Heading = "Organizing Work for Reliable Execution",
                    Intro = "Large outcomes become manageable when work is divided into small, observable activities with clear ownership. Reliable execution depends on realistic sequencing, visible dependencies, and timely review.",
                    Topics = new TopicData[]
                    {
                        new TopicData
                        {
                            Title = "4. Break Work into Activities",
                            Body1 = "Each activity should have a clear purpose, an owner, an expected result, and a practical completion window. Replace broad tasks with actions that can be reviewed and verified.",
                            Body2 = "Arrange related activities in a logical sequence. Identify which tasks can run in parallel and which tasks must wait for information, approval, materials, or the completion of earlier work.",
                            Highlight = "Every activity should produce an observable result that contributes directly to the agreed outcome.",
                            HighlightBold = true
                        },
                        new TopicData
                        {
                            Title = "5. Estimate Time and Effort",
                            Body1 = "Consider workload, staff availability, review cycles, dependencies, and possible rework. Use a range when uncertainty is high and refine estimates as knowledge improves.",
                            Body2 = "Compare new estimates with similar completed work when reliable historical information is available. Document the assumptions behind each estimate so changes can be understood later.",
                            Highlight = "An estimate is a planning tool, not a guarantee. Estimates should become more accurate as uncertainty is reduced.",
                            HighlightBold = false
                        },
                        new TopicData
                        {
                            Title = "6. Manage Dependencies",
                            Body1 = "Record the required input, the person or system providing it, the date it is needed, and the alternative available if the dependency is delayed.",
                            Body2 = "High-impact dependencies should have an owner, a required date, a warning sign, and a fallback action."
                        }
                    },
                    Checkpoint = "Checkpoint: Verify responsibilities, sequence, estimates, required inputs, target dates, and fallback actions."
                },
                new SectionData
                {
                    Badge = "SECTION 3",
                    Heading = "Communication, Risk, and Quality",
                    Intro = "Execution remains reliable when progress is visible, risks are actively managed, and quality is reviewed throughout the work. Clear communication allows small issues to be addressed before they become urgent.",
                    Topics = new TopicData[]
                    {
                        new TopicData
                        {
                            Title = "7. Communicate Progress",
                            Body1 = "A useful update includes completed work, current work, upcoming milestones, decisions required, and issues that could change the plan. The level of detail may vary by audience, but the underlying facts should remain consistent.",
                            Body2 = "Avoid using percentages without supporting evidence. Connect progress statements to completed deliverables, approved decisions, verified tests, or other observable results.",
                            Highlight = "Progress reports should support decisions with concise information, reliable evidence, and clear next actions.",
                            HighlightBold = true
                        },
                        new TopicData
                        {
                            Title = "8. Identify and Respond to Risk",
                            Body1 = "For each significant risk, record the cause, possible effect, warning signs, proposed response, and responsible owner. Focus first on risks that could materially affect the outcome.",
                            Body2 = "Responses may reduce likelihood, reduce impact, transfer responsibility, avoid the risky activity, or accept the risk with a prepared contingency. Review the response when conditions change.",
                            Highlight = "Preparation converts risk management from passive observation into practical action.",
                            HighlightBold = false
                        },
                        new TopicData
                        {
                            Title = "9. Review Quality",
                            Body1 = "Define acceptance criteria early and connect each criterion to a review or test. Use realistic examples, representative data, boundary conditions, and failure scenarios where appropriate. When an issue is corrected, verify the direct correction and nearby behavior that may have been affected.",
                            Body2 = "Quality should be planned throughout the work, not inspected only at the end."
                        }
                    },
                    Checkpoint = "Checkpoint: Review evidence, risks, edge cases, acceptance criteria, unresolved issues, and required decisions."
                },
                new SectionData
                {
                    Badge = "SECTION 4",
                    Heading = "Change, Decisions, and Continuous Improvement",
                    Intro = "Well-managed work concludes with explicit decisions, controlled change, confirmed acceptance, and lessons that improve future activities. Completion should leave both the result and the working process in a better state.",
                    Topics = new TopicData[]
                    {
                        new TopicData
                        {
                            Title = "10. Handle Change",
                            Body1 = "Describe the reason for a proposed change and evaluate its effect on scope, schedule, cost, quality, dependencies, and risk before deciding whether to accept it.",
                            Body2 = "Record whether the change is accepted, deferred, or declined. If accepted, update the relevant plan, communicate the decision, and confirm that affected owners understand the new expectation.",
                            Highlight = "Every accepted change should update the plan, responsibilities, schedule, and communication affected by the change.",
                            HighlightBold = true
                        },
                        new TopicData
                        {
                            Title = "11. Record Important Decisions",
                            Body1 = "A useful decision record includes the question, options considered, selected option, reason, owner, date, and assumptions that influenced the choice.",
                            Body2 = "Decision records prevent repeated discussion and help new participants understand the background. Revisit a decision when the supporting assumptions are no longer valid.",
                            Highlight = "Clear decision records preserve context, improve accountability, and support consistent future action.",
                            HighlightBold = false
                        },
                        new TopicData
                        {
                            Title = "12. Close and Learn",
                            Body1 = "Confirm that acceptance criteria are met, transfer remaining responsibilities, resolve or assign outstanding items, and archive the most useful records. Conduct a short review of what worked, what created difficulty, and what should change next time. Convert valuable lessons into specific actions for future work.",
                            Body2 = "Completion includes delivery, acceptance, ownership transfer, documentation, and learning."
                        }
                    },
                    Checkpoint = "Final checkpoint: Confirm acceptance, ownership, outstanding actions, retained records, and specific improvement commitments."
                }
            };

            for (int i = 0; i < sections.Length; i++)
            {
                PdfPage page = doc.Pages.Add();
                DrawSectionPage(page, sections[i], i + 1);
            }

            MemoryStream stream = new MemoryStream();
            await doc.SaveAsync(stream);
            doc.Close(true);
            Save(stream, "HeadersAndFooters.pdf");
        }

        private void DrawSectionPage(PdfPage page, SectionData section, int pageNumber)
        {
            PdfGraphics g = page.Graphics;
            float pageW = page.GetClientSize().Width;
            float pageH = page.GetClientSize().Height;
            g.TranslateTransform(0, 2);

            PdfBrush lightBg = new PdfSolidBrush(System.Drawing.Color.FromArgb(239, 244, 249));
            PdfBrush whiteBrush = new PdfSolidBrush(System.Drawing.Color.White);
            PdfBrush navyBrush = new PdfSolidBrush(System.Drawing.Color.FromArgb(28, 53, 86));
            PdfBrush orangeBrush = new PdfSolidBrush(System.Drawing.Color.FromArgb(232, 142, 45));
            PdfBrush headingBrush = new PdfSolidBrush(System.Drawing.Color.FromArgb(35, 65, 110));
            PdfBrush introBrush = new PdfSolidBrush(System.Drawing.Color.FromArgb(85, 95, 105));
            PdfBrush bodyBrush = new PdfSolidBrush(System.Drawing.Color.FromArgb(25, 35, 45));
            PdfBrush warmBoxBrush = new PdfSolidBrush(System.Drawing.Color.FromArgb(250, 244, 232));
            PdfBrush checkpointBoxBrush = new PdfSolidBrush(System.Drawing.Color.FromArgb(230, 238, 247));

            g.DrawRectangle(lightBg, new RectangleF(0, 0, pageW, pageH));
            g.DrawRectangle(whiteBrush, new RectangleF(20, 12, pageW - 40, pageH - 18));
            g.DrawRectangle(navyBrush, new RectangleF(20, 12, 9, pageH - 18));

            // Orange page-number tab
            g.DrawRectangle(orangeBrush, new RectangleF(pageW - 76, 12, 56, 25));
            PdfFont tabFont = new PdfStandardFont(PdfFontFamily.Helvetica, 12, PdfFontStyle.Bold);
            g.DrawString(pageNumber.ToString("00"), tabFont, whiteBrush, new RectangleF(pageW - 66, 12, 46, 25), new PdfStringFormat(PdfTextAlignment.Left, PdfVerticalAlignment.Middle));

            // Section badge
            g.DrawRectangle(orangeBrush, new RectangleF(47, 24, 92, 18));
            PdfFont badgeFont = new PdfStandardFont(PdfFontFamily.Helvetica, 8, PdfFontStyle.Bold);
            g.DrawString(section.Badge, badgeFont, whiteBrush, new RectangleF(55, 24, 84, 18), new PdfStringFormat(PdfTextAlignment.Left, PdfVerticalAlignment.Middle));

            // Section heading
            PdfFont headingFont = new PdfStandardFont(PdfFontFamily.Helvetica, 17, PdfFontStyle.Bold);
            g.DrawString(section.Heading, headingFont, headingBrush, new PointF(47, 53));

            PdfStringFormat justifyFormat = new PdfStringFormat(PdfTextAlignment.Justify);

            // Intro
            PdfFont italicFont = new PdfStandardFont(PdfFontFamily.Helvetica, 10, PdfFontStyle.Italic);
            g.DrawString(section.Intro, italicFont, introBrush, new RectangleF(47, 93, 421, 45), justifyFormat);

            PdfFont topicTitleFont = new PdfStandardFont(PdfFontFamily.Helvetica, 12, PdfFontStyle.Bold);
            PdfFont bodyFont = new PdfStandardFont(PdfFontFamily.Helvetica, 10);
            PdfFont bodyBoldFont = new PdfStandardFont(PdfFontFamily.Helvetica, 10, PdfFontStyle.Bold);

            float[] topicYs = { 146f, 309f, 472f };
            for (int t = 0; t < section.Topics.Length; t++)
            {
                TopicData topic = section.Topics[t];
                float y = topicYs[t];

                g.DrawRectangle(orangeBrush, new RectangleF(47, y + 4, 4, 19));
                g.DrawString(topic.Title, topicTitleFont, headingBrush, new PointF(59, y));

                g.DrawString(topic.Body1, bodyFont, bodyBrush, new RectangleF(47, y + 28, 421, 49), justifyFormat);
                PdfFont body2Font = string.IsNullOrEmpty(topic.Highlight)
                    ? new PdfStandardFont(PdfFontFamily.Helvetica, 10, PdfFontStyle.Underline)
                    : bodyFont;
                float body1Height = bodyFont.MeasureString(topic.Body1, 421, justifyFormat).Height;
                float body2Y = body1Height > 40 ? y + 83 : y + 77;
                g.DrawString(topic.Body2, body2Font, bodyBrush, new RectangleF(47, body2Y, 421, 42), justifyFormat);

                if (!string.IsNullOrEmpty(topic.Highlight))
                {
                    if (topic.HighlightBold)
                    {
                        g.DrawRectangle(warmBoxBrush, new RectangleF(47, y + 128, 421, 30));
                        g.DrawString(topic.Highlight, bodyBoldFont, bodyBrush, new RectangleF(58, y + 130, 399, 26), justifyFormat);
                    }
                    else
                    {
                        g.DrawString(topic.Highlight, italicFont, introBrush, new RectangleF(47, y + 126, 421, 30), justifyFormat);
                    }
                }
            }

            // Checkpoint box
            g.DrawRectangle(checkpointBoxBrush, new RectangleF(47, 588, 421, 45));
            PdfPen leftBorderPen = new PdfPen(System.Drawing.Color.FromArgb(35, 65, 110), 3f);
            g.DrawLine(leftBorderPen, new PointF(47, 588), new PointF(47, 633));
            PdfPen bottomBorderPen = new PdfPen(System.Drawing.Color.FromArgb(35, 65, 110), 1f);
            g.DrawLine(bottomBorderPen, new PointF(47, 630), new PointF(468, 630));

            PdfFont cpFont = new PdfStandardFont(PdfFontFamily.Helvetica, 9, PdfFontStyle.Italic);
            g.DrawString(section.Checkpoint, cpFont, headingBrush, new RectangleF(60, 592, 395, 36), justifyFormat);
        }

        private void AddDocumentHeader(PdfDocument doc, string title, string description)
        {
            RectangleF rect = new RectangleF(0, 0, doc.PageSettings.Width - doc.PageSettings.Margins.Left - doc.PageSettings.Margins.Right, 72);
            PdfPageTemplateElement header = new PdfPageTemplateElement(rect);

            PdfGraphics g = header.Graphics;
            float w = rect.Width;
            float h = rect.Height;

            PdfBrush navyBrush = new PdfSolidBrush(System.Drawing.Color.FromArgb(28, 53, 86));
            PdfBrush orangeBrush = new PdfSolidBrush(System.Drawing.Color.FromArgb(232, 142, 45));
            PdfBrush whiteBrush = new PdfSolidBrush(System.Drawing.Color.White);
            PdfBrush subtitleBrush = new PdfSolidBrush(System.Drawing.Color.FromArgb(205, 218, 232));

            g.DrawRectangle(navyBrush, new RectangleF(0, 0, w, h));
            g.DrawRectangle(orangeBrush, new RectangleF(w - 112, 0, 112, h));

            Stream imgStream = typeof(HeadersAndFooters).GetTypeInfo().Assembly.GetManifestResourceStream("Syncfusion.SampleBrowser.UWP.Pdf.Pdf.Assets.header_icon.png");
            PdfBitmap icon = new PdfBitmap(imgStream);
            g.DrawImage(icon, new RectangleF(w - 91, 7, 58, 58));

            PdfFont titleFont = new PdfStandardFont(PdfFontFamily.Helvetica, 15, PdfFontStyle.Bold);
            g.DrawString(title, titleFont, whiteBrush, new PointF(28, 16));

            PdfFont descFont = new PdfStandardFont(PdfFontFamily.Helvetica, 8);
            g.DrawString(description, descFont, subtitleBrush, new PointF(28, 42));

            PdfPen linePen = new PdfPen(System.Drawing.Color.White, 1f);
            g.DrawLine(linePen, new PointF(28, 64), new PointF(380, 64));

            doc.Template.Top = header;
        }

        private void AddDocumentFooter(PdfDocument doc, string footerText)
        {
            RectangleF rect = new RectangleF(0, 0, doc.PageSettings.Width - doc.PageSettings.Margins.Left - doc.PageSettings.Margins.Right, 42);
            PdfPageTemplateElement footer = new PdfPageTemplateElement(rect);

            PdfGraphics g = footer.Graphics;
            float w = rect.Width;
            float h = rect.Height;

            PdfBrush navyBrush = new PdfSolidBrush(System.Drawing.Color.FromArgb(28, 53, 86));
            PdfBrush orangeBrush = new PdfSolidBrush(System.Drawing.Color.FromArgb(232, 142, 45));
            PdfBrush whiteBrush = new PdfSolidBrush(System.Drawing.Color.White);

            g.DrawRectangle(navyBrush, new RectangleF(0, 0, w, h));
            g.DrawRectangle(orangeBrush, new RectangleF(0, 0, 10, h));

            PdfFont font = new PdfStandardFont(PdfFontFamily.Helvetica, 8);
            g.DrawString(footerText, font, whiteBrush, new PointF(25, 12));

            PdfPageNumberField pageNumber = new PdfPageNumberField(font, whiteBrush);
            PdfPageCountField count = new PdfPageCountField(font, whiteBrush);
            PdfCompositeField compositeField = new PdfCompositeField(font, whiteBrush, "Page {0} of {1}", pageNumber, count);
            compositeField.Draw(g, new PointF(w - 66, 16));

            doc.Template.Bottom = footer;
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
