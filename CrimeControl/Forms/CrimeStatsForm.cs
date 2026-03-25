using System.Windows.Forms.DataVisualization.Charting;
using CrimeControl.Repository;
using CrimeControl.Reporting;
using CrimeControl.Models;

namespace CrimeControl.Forms;

public partial class CrimeStatsForm : Form
{
    private readonly CrimeRepository _crimeRepository = new(Program.Configuration);
    private readonly PersonCriminalRepository _personCriminalRepository = PersonCriminalRepository.Instance;
    private readonly JudgmentRepository _judgmentRepository = new(Program.Configuration);
    private readonly CriminalGangRepository _criminalGangRepository = new(Program.Configuration);
    private readonly GangMemberRepository _gangMemberRepository = new(Program.Configuration);
    private readonly Chart _chartCrimes = new();
    private readonly Chart _chartPersonTypes = new();
    private readonly Chart _chartJudgments = new();
    private readonly Chart _chartGangs = new();

    private readonly Button _generateReportButton = new();
    private readonly WordReportService _reportService = new();
    private async Task GenerateChartCrimes()
    {
        var crimes = await _crimeRepository.GetAll();
        var crimesByType = crimes.GroupBy(c => c.CrimeTitle);
        var area = new ChartArea();
        var series = new Series
        {
            Label = "#PERCENT{P0}",
            LegendText = "#VALX",
            ChartType = SeriesChartType.Pie,
            Font = new Font("Arial", 9, FontStyle.Bold),
        };
        foreach (var crimeByType in crimesByType)
        {
            series.Points.AddXY(crimeByType.Key, crimeByType.Count());
        }

        var legend = new Legend("Crimes")
        {
            LegendStyle = LegendStyle.Table,
            TableStyle = LegendTableStyle.Wide,
            IsDockedInsideChartArea = false,
            Docking = Docking.Bottom,
            Alignment = StringAlignment.Center,
            Font = new Font("Arial", 9, FontStyle.Bold),
        };
        _chartCrimes.Titles.Add("Crimes by Type");
        _chartCrimes.Titles[0].Font = new Font("Arial", 12, FontStyle.Bold);
        _chartCrimes.Titles[0].Alignment = ContentAlignment.TopCenter;
        _chartCrimes.Legends.Add(legend);
        _chartCrimes.Series.Add(series);
        _chartCrimes.ChartAreas.Add(area);
    }


    //private async Task GenerateChartPersonTypes()
    //{
    //    var personCriminals = (await _personCriminalRepository.GetAll()).ToList();
    //    var judgments = (await _judgmentRepository.GetAll()).ToList();
    //    var statuses = new[] { "Wanted", "Dead", "Archived", "Arrested", "Free" };
    //    var dead = personCriminals.Count(p => p.IsDead);
    //    var wanted = personCriminals.Count(p => p.Wanted);
    //    var archived = personCriminals.Count(p => p.IsArchive);
    //    var arrested = (from person in personCriminals
    //        join judgment in judgments on person.IdCriminal equals judgment.IdPersonCriminal
    //        where judgment.SentencedTo > DateTime.Now
    //        select person).ToList();
    //    var free = personCriminals.Where(p => p is { IsDead: false, Wanted: false, IsArchive: false }).Except(arrested).Count();
    //    var area = new ChartArea();
    //    var series = new Series
    //    {
    //        Label = "#PERCENT{P0}",
    //        LegendText = "#VALX",
    //        ChartType = SeriesChartType.Pie,
    //        Font = new Font("Arial", 9, FontStyle.Bold),
    //    };

    //    series.Points.AddXY(statuses[0], wanted);
    //    series.Points.AddXY(statuses[1], dead);
    //    series.Points.AddXY(statuses[2], archived);
    //    series.Points.AddXY(statuses[3], arrested.Count);
    //    series.Points.AddXY(statuses[4], free);

    //    var legend = new Legend("Person Types")
    //    {
    //        LegendStyle = LegendStyle.Table,
    //        TableStyle = LegendTableStyle.Wide,
    //        IsDockedInsideChartArea = false,
    //        Docking = Docking.Bottom,
    //        Alignment = StringAlignment.Center,
    //        Font = new Font("Arial", 9, FontStyle.Bold),
    //    };

    //    _chartPersonTypes.Titles.Add("Person Types");
    //    _chartPersonTypes.Titles[0].Font = new Font("Arial", 12, FontStyle.Bold);
    //    _chartPersonTypes.Titles[0].Alignment = ContentAlignment.TopCenter;
    //    _chartPersonTypes.Legends.Add(legend);
    //    _chartPersonTypes.Series.Add(series);
    //    _chartPersonTypes.ChartAreas.Add(area);

    //}

    private async Task GenerateChartAgeStatistics()
    {
        var personCriminals = (await _personCriminalRepository.GetAll()).ToList();
        var currentDate = DateTime.Today;
        int under18Count = 0;
        int between18and24Count = 0;
        int between24and60Count = 0;
        int above60Count = 0;

        foreach (var criminal in personCriminals)
        {
            int age = currentDate.Year - criminal.BirthDate.Year; 


            if (age < 18)
            {
                under18Count++;
            }
            else if (age >= 18 && age < 24)
            {
                between18and24Count++;
            }
            else if (age >= 24 && age < 60)
            {
                between24and60Count++;
            }
            else
            {
                above60Count++;
            }
        }
        ChartArea ageChartArea = new ChartArea();
        Series ageSeries = new Series
        {
            ChartType = SeriesChartType.Column, 
            XValueType = ChartValueType.String
        };
        ageSeries.Points.AddXY("Under 18", under18Count);
        ageSeries.Points.AddXY("18-24", between18and24Count);
        ageSeries.Points.AddXY("24-60", between24and60Count);
        ageSeries.Points.AddXY("60+", above60Count);
        _chartPersonTypes.Series.Add(ageSeries);
        _chartPersonTypes.ChartAreas.Add(ageChartArea);
    }


    public async Task GenerateChartJudgments()
    {
        var judgments = await _judgmentRepository.GetAll();
        var judgmentsByLen = judgments.GroupBy(j => j.SentencedTo.Year - DateTime.Now.Year);
        var area = new ChartArea();
        var series = new Series
        {
            Label = "#PERCENT{P0}",
            LegendText = "#VALX",
            ChartType = SeriesChartType.Pie,
            Font = new Font("Arial", 9, FontStyle.Bold),
        };
        
        foreach (var judgmentByLen in judgmentsByLen)
        {
            series.Points.AddXY($"{judgmentByLen.Key} years", judgmentByLen.Count());
        }
        
        var legend = new Legend("Judgments")
        {
            LegendStyle = LegendStyle.Table,
            TableStyle = LegendTableStyle.Wide,
            IsDockedInsideChartArea = false,
            Docking = Docking.Bottom,
            Alignment = StringAlignment.Center,
            Font = new Font("Arial", 9, FontStyle.Bold),
        };
        
        _chartJudgments.Titles.Add("Judgments by Length");
        _chartJudgments.Titles[0].Font = new Font("Arial", 12, FontStyle.Bold);
        _chartJudgments.Titles[0].Alignment = ContentAlignment.TopCenter;
        _chartJudgments.Legends.Add(legend);
        _chartJudgments.Series.Add(series);
        _chartJudgments.ChartAreas.Add(area);
        
    }
    
    private async Task GenerateChartGangs()
    {
        var gangs = (await _criminalGangRepository.GetAll()).ToList();
        var gangMembers = await _gangMemberRepository.GetAll();
        var gangsBySize = gangMembers.GroupBy(g => g.IdGang);
        
        var area = new ChartArea();
        var series = new Series
        {
            Label = "#VALY",
            LegendText = "#VALX",
            ChartType = SeriesChartType.Pie,
            Font = new Font("Arial", 9, FontStyle.Bold),
        };
        
        foreach (var gangBySize in gangsBySize)
        {
            series.Points.AddXY($"{gangBySize.Key}", gangBySize.Count());
        }
        foreach (var point in series.Points)
        {
            point.AxisLabel = gangs.First(g => g.IdGang == int.Parse(point.AxisLabel)).NameGang;
        }
        
        var legend = new Legend("Gangs")
        {
            LegendStyle = LegendStyle.Table,
            TableStyle = LegendTableStyle.Wide,
            IsDockedInsideChartArea = false,
            Docking = Docking.Bottom,
            Alignment = StringAlignment.Center,
            Font = new Font("Arial", 9, FontStyle.Bold),
        };
        
        _chartGangs.Titles.Add("Gangs by Size");
        _chartGangs.Titles[0].Font = new Font("Arial", 12, FontStyle.Bold);
        _chartGangs.Titles[0].Alignment = ContentAlignment.TopCenter;
        _chartGangs.Legends.Add(legend);
        _chartGangs.Series.Add(series);
        _chartGangs.ChartAreas.Add(area);
        
    }

    public CrimeStatsForm()
    {
        InitializeComponent();
        _chartCrimes.Dock = DockStyle.Fill;
        _chartPersonTypes.Dock = DockStyle.Fill;
        _chartJudgments.Dock = DockStyle.Fill;
        _chartGangs.Dock = DockStyle.Fill;
        chartPanel1.Controls.Add(_chartCrimes);
        chartPanel2.Controls.Add(_chartPersonTypes);
        chartPanel3.Controls.Add(_chartJudgments);
        chartPanel4.Controls.Add(_chartGangs);

        _generateReportButton.Text = "Generate Report";
        _generateReportButton.Width = 140;
        _generateReportButton.Height = 35;
        _generateReportButton.Top = 10;
        _generateReportButton.Left = 10;
        _generateReportButton.Click += GenerateReportBtn_Click;
        Controls.Add(_generateReportButton);
        _generateReportButton.BringToFront();
    }

    private async void CrimeStatsForm_Load(object sender, EventArgs e)
    {
        await Task.WhenAll(
     GenerateChartCrimes(),
     GenerateChartAgeStatistics(),
     GenerateChartJudgments(),
     GenerateChartGangs()
 );
    }

    private async void GenerateReportBtn_Click(object sender, EventArgs e) {
        var crimesTask = _crimeRepository.GetAll();
        var criminalsTask = _personCriminalRepository.GetAll();
        var judgmentsTask = _judgmentRepository.GetAll();

        await Task.WhenAll(crimesTask, criminalsTask, judgmentsTask);

        var crimes = crimesTask.Result;
        var criminals = criminalsTask.Result;
        var judgments = judgmentsTask.Result;

        var desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        var reportPath = desktopPath + "\\CrimeReport.docx";

        var chart1Path = desktopPath + "\\chart_crimes.png";
        var chart2Path = desktopPath + "\\chart_age.png";
        var chart3Path = desktopPath + "\\chart_gangs.png";
        var chart4Path = desktopPath + "\\chart_judgments.png";

        _chartCrimes.SaveImage(chart1Path, ChartImageFormat.Png);
        _chartPersonTypes.SaveImage(chart2Path, ChartImageFormat.Png);
        _chartGangs.SaveImage(chart3Path, ChartImageFormat.Png);
        _chartJudgments.SaveImage(chart4Path, ChartImageFormat.Png);

        _reportService.GenerateCrimeStatisticsReport(
            crimes, criminals, judgments,
            reportPath,
            chart1Path, chart2Path, chart3Path, chart4Path);

        MessageBox.Show("Report generated on Desktop");
    }
}