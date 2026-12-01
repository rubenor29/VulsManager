using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VulsManager.Models.ScanResults;
using VulsManager.Models.VulnInfos;
using VulsManager.Serialization;

namespace VulsManager.NativeUI.ViewModels;

public partial class MainViewModel(IStorageProvider storageProvider) : ViewModelBase
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasReport))]
    [NotifyPropertyChangedFor(nameof(HasNoReport))]
    [NotifyPropertyChangedFor(nameof(HasEmptySelection))]
    private ReportViewModel? report;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNotLoading))]
    [NotifyPropertyChangedFor(nameof(HasNoReport))]
    [NotifyPropertyChangedFor(nameof(HasEmptySelection))]
    private bool isLoading;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    [NotifyPropertyChangedFor(nameof(HasNoReport))]
    [NotifyPropertyChangedFor(nameof(HasEmptySelection))]
    private string? errorMessage;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasNoReport))]
    [NotifyPropertyChangedFor(nameof(HasEmptySelection))]
    private bool hasAttemptedSelection;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FileButtonText))]
    private string? selectedFileName;

    public bool HasReport => Report is not null;
    public string FileButtonText => SelectedFileName ?? "Elegir archivo";
    public bool IsNotLoading => !IsLoading;
    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);
    public bool HasNoReport =>
        Report is null && !IsLoading && ErrorMessage is null && !HasAttemptedSelection;
    public bool HasEmptySelection =>
        Report is null && !IsLoading && ErrorMessage is null && HasAttemptedSelection;
    [RelayCommand]
    private async Task SelectFileAsync()
    {
        IsLoading = true;
        ErrorMessage = null;
        Report = null;
        SelectedFileName = null;
        HasAttemptedSelection = false;

        try
        {
            var files = await storageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Selecciona un archivo",
                AllowMultiple = false,
            });

            var file = files.FirstOrDefault();
            if (file is null)
            {
                HasAttemptedSelection = true;
                return;
            }

            string json;
            try
            {
                await using var stream = await file.OpenReadAsync();
                using var reader = new StreamReader(stream, Encoding.UTF8);
                json = await reader.ReadToEndAsync();
            }
            catch (IOException exception)
            {
                ErrorMessage = $"No se pudo leer el archivo: {exception.Message}";
                return;
            }
            catch (UnauthorizedAccessException exception)
            {
                ErrorMessage = $"No se pudo leer el archivo: {exception.Message}";
                return;
            }

            ScanResult scanResult;
            try
            {
                scanResult = await Task.Run(() => ScanResultSerializer.Deserialize(json));
            }
            catch (JsonException)
            {
                ErrorMessage = "El archivo seleccionado no tiene un formato válido.";
                return;
            }
            catch (InvalidOperationException)
            {
                ErrorMessage = "El archivo seleccionado no tiene un formato válido.";
                return;
            }

            Report = new ReportViewModel(scanResult, file.Name);
            SelectedFileName = file.Name;
            HasAttemptedSelection = true;
        }
        catch (InvalidOperationException exception)
        {
            ErrorMessage = $"No se pudo abrir el selector de archivos: {exception.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }
}

public sealed class ReportViewModel
{
    public ReportViewModel(ScanResult report, string fileName)
    {
        Report = report;
        FileName = fileName;
        Cves = (report.ScannedCves ?? [])
            .Select(cve => new CveReportItemViewModel(cve.Key, cve.Value))
            .ToArray();
    }

    public ScanResult Report { get; }
    public string FileName { get; }
    public string ReportTitle => $"Servidor: {Report.ServerName}";
    public string PlatformLabel => Report.Platform.Name != "other"
        ? Report.Platform.Name.ToUpperInvariant()
        : "No";
    public string CveCountLabel => $"({Cves.Count})";
    public IReadOnlyList<CveReportItemViewModel> Cves { get; }
    public bool HasNoIpv4 => Report.Ipv4Addrs is not { Count: > 0 };
    public bool HasNoIpv6 => Report.Ipv6Addrs is not { Count: > 0 };
    public bool HasNoCves => Cves.Count == 0;
}

public sealed class CveReportItemViewModel
{
    public CveReportItemViewModel(string id, VulnInfo vulnerability)
    {
        Id = id;
        AffectedPackages = (vulnerability.AffectedPackages ?? [])
            .Select(package => new AffectedPackageViewModel(package))
            .ToArray();
    }

    public string Id { get; }
    public IReadOnlyList<AffectedPackageViewModel> AffectedPackages { get; }
    public bool HasAffectedPackages => AffectedPackages.Count > 0;
    public bool HasNoAffectedPackages => !HasAffectedPackages;
}

public sealed class AffectedPackageViewModel
{
    public AffectedPackageViewModel(PackageFixStatus package)
    {
        Name = Format(package.Name);
        Fixed = package.NotFixedYet switch
        {
            true => "No",
            false => "Sí",
            null => "N/A",
        };
        FixState = Format(package.FixState);
        FixedIn = Format(package.FixedIn);
    }

    public string Name { get; }
    public string Fixed { get; }
    public string FixState { get; }
    public string FixedIn { get; }

    private static string Format(string? value) =>
        string.IsNullOrWhiteSpace(value) ? "N/A" : value;
}
