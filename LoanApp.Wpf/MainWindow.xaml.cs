using System;
using System.Globalization;
using System.Windows;
using Microsoft.Win32;
using LoanApp.Comparers;
using LoanApp.Exceptions;
using LoanApp.Loans;
using LoanApp.Models;
using LoanApp.Services;
using LoanApp.Abstractions;


namespace LoanApp.Wpf;

public partial class MainWindow : Window
{
    private LoanProject _current = new();

    public MainWindow()
    {
        InitializeComponent();

        LoanKindCombo.Items.Add("Równe (Annuity)");
        LoanKindCombo.Items.Add("Malejące (Decreasing)");
        LoanKindCombo.SelectedIndex = 0;

        PrincipalBox.Text = "200000";
        RateBox.Text = "7.2";
        MonthsBox.Text = "240";
        StartDatePicker.SelectedDate = DateTime.Today;

        SummaryText.Text = "Uzupełnij parametry i kliknij „Generuj”.";
    }

    private void Generate_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var principal = decimal.Parse(PrincipalBox.Text, CultureInfo.InvariantCulture);
            var rate = decimal.Parse(RateBox.Text, CultureInfo.InvariantCulture);
            var months = int.Parse(MonthsBox.Text, CultureInfo.InvariantCulture);
            var start = StartDatePicker.SelectedDate ?? DateTime.Today;

            var p = new LoanParameters
            {
                Principal = principal,
                AnnualInterestRate = rate,
                TermMonths = months,
                StartDate = start
            };

            Loan loan = LoanKindCombo.SelectedIndex == 1
                ? new DecreasingLoan(p)
                : new AnnuityLoan(p);

            var schedule = loan.GenerateSchedule();

            _current = new LoanProject
            {
                LoanKind = loan.GetDisplayName(),
                Parameters = p,
                Schedule = schedule
            };

            
            decimal totalToPay = 0m;
            decimal totalInterest = 0m;
            decimal maxInstallment = decimal.MinValue;
            decimal minInstallment = decimal.MaxValue;

            for (int i = 0; i < schedule.Count; i++)
            {
                var inst = schedule[i];

                totalToPay += inst.Total;
                totalInterest += inst.InterestPart;

                if (inst.Total > maxInstallment)
                    maxInstallment = inst.Total;

                if (inst.Total < minInstallment)
                    minInstallment = inst.Total;
            }

            ScheduleGrid.ItemsSource = schedule;

            SummaryText.Text =
                $"{loan.GetDisplayName()} | rat: {schedule.Count} | " +
                $"suma odsetek: {totalInterest:F2} | suma spłaty: {totalToPay:F2} | " +
                $"min rata: {minInstallment:F2} | max rata: {maxInstallment:F2}";
        }
        catch (InvalidLoanParametersException ex)
        {
            MessageBox.Show(ex.Message, "Błędne parametry", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        catch (ScheduleCalculationException ex)
        {
            MessageBox.Show(ex.Message, "Błąd obliczeń", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }


    private void SortNr_Click(object sender, RoutedEventArgs e)
    {
        if (_current.Schedule.Count == 0) return;

        _current.Schedule.Sort();
        ScheduleGrid.ItemsSource = null;
        ScheduleGrid.ItemsSource = _current.Schedule;

        SummaryText.Text = "Posortowano po numerze raty (IComparable).";
    }

    private void SortTotal_Click(object sender, RoutedEventArgs e)
    {
        if (_current.Schedule.Count == 0) return;

        _current.Schedule.Sort(new InstallmentTotalComparer());
        ScheduleGrid.ItemsSource = null;
        ScheduleGrid.ItemsSource = _current.Schedule;

        SummaryText.Text = "Posortowano po kwocie raty (IComparer).";
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var dlg = new SaveFileDialog { Filter = "JSON (*.json)|*.json", FileName = "loan.json" };
            if (dlg.ShowDialog() != true) return;

            JsonStorage.Save(dlg.FileName, _current);
            SummaryText.Text = "Zapisano projekt do JSON.";
        }
        catch (StorageException ex)
        {
            MessageBox.Show(ex.Message, "Błąd zapisu", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Load_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var dlg = new OpenFileDialog { Filter = "JSON (*.json)|*.json" };
            if (dlg.ShowDialog() != true) return;

            _current = JsonStorage.Load(dlg.FileName);

            PrincipalBox.Text = _current.Parameters.Principal.ToString(CultureInfo.InvariantCulture);
            RateBox.Text = _current.Parameters.AnnualInterestRate.ToString(CultureInfo.InvariantCulture);
            MonthsBox.Text = _current.Parameters.TermMonths.ToString(CultureInfo.InvariantCulture);
            StartDatePicker.SelectedDate = _current.Parameters.StartDate;

            LoanKindCombo.SelectedIndex = _current.LoanKind.Contains("Decreasing") ? 1 : 0;

            ScheduleGrid.ItemsSource = _current.Schedule;
            SummaryText.Text = "Wczytano projekt z JSON.";
        }
        catch (StorageException ex)
        {
            MessageBox.Show(ex.Message, "Błąd odczytu", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
