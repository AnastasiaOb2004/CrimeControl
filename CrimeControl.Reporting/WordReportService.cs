using System;
using System.Collections.Generic;
using System.Linq;
using CrimeControl.Models;
using Word = Microsoft.Office.Interop.Word;

namespace CrimeControl.Reporting {
    public class WordReportService {
        public void GenerateCrimeStatisticsReport(
            IEnumerable<Crime> crimes,
            IEnumerable<PersonCriminal> criminals,
            IEnumerable<Judgment> judgments,
            string filePath,
            string crimesChartPath,
            string ageChartPath,
            string gangsChartPath,
            string judgmentsChartPath) {
            var wordApp = new Word.Application();
            var document = wordApp.Documents.Add();

            try {
                Word.Paragraph title = document.Content.Paragraphs.Add();
                title.Range.Text = "CRIME CONTROL SYSTEM - STATISTICAL REPORT";
                title.Range.Font.Size = 18;
                title.Range.Font.Bold = 1;
                title.Range.InsertParagraphAfter();

                Word.Paragraph date = document.Content.Paragraphs.Add();
                date.Range.Text = "Generated: " + DateTime.Now;
                date.Range.InsertParagraphAfter();

                Word.Paragraph section1 = document.Content.Paragraphs.Add();
                section1.Range.Text = "1. General statistics";
                section1.Range.Font.Bold = 1;
                section1.Range.Font.Size = 14;
                section1.Range.InsertParagraphAfter();

                Word.Paragraph totalInfo = document.Content.Paragraphs.Add();
                totalInfo.Range.Text =
                    "Total crimes: " + crimes.Count() + Environment.NewLine +
                    "Total criminals: " + criminals.Count() + Environment.NewLine +
                    "Total judgments: " + judgments.Count();
                totalInfo.Range.InsertParagraphAfter();

                InsertChartWithTitle(document, "Crimes by Type", crimesChartPath);
                InsertChartWithTitle(document, "Criminal Age Groups", ageChartPath);
                InsertChartWithTitle(document, "Gangs by Size", gangsChartPath);
                InsertChartWithTitle(document, "Judgments by Length", judgmentsChartPath);

                document.SaveAs2(filePath);
            } finally {
                document.Close();
                wordApp.Quit();
            }
        }

        private void InsertChartWithTitle(Word.Document document, string title, string imagePath) {
            Word.Paragraph chartTitle = document.Content.Paragraphs.Add();
            chartTitle.Range.Text = title;
            chartTitle.Range.Font.Bold = 1;
            chartTitle.Range.Font.Size = 13;
            chartTitle.Range.InsertParagraphAfter();

            Word.Paragraph imageParagraph = document.Content.Paragraphs.Add();
            imageParagraph.Range.InlineShapes.AddPicture(imagePath);
            imageParagraph.Range.InsertParagraphAfter();
        }
    }
}