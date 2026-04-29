using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ClosedXML.Excel;
using Microsoft.Playwright;
using TechTalk.SpecFlow;

namespace SpecFlowProject.Pom;

public class AlternativePanelPage : Base
{
    private const string DownloadedFilePathKey = "AlternativePanel.DownloadedFilePath";
    private const string SupplierLevelDownloadWarningText = "Item may be sold in a different case pack or unit size. Quantities are not automatically adjusted.";
    private readonly ScenarioContext _scenarioContext;
    private string? _downloadedFilePath;

    public AlternativePanelPage(IPage page, ScenarioContext scenarioContext) : base(page)
    {
        _scenarioContext = scenarioContext;
    }

    private ILocator addLineItemButton => Page.Locator("#master-center-pane > div.poItemsHeaderContainer > div:nth-child(2) > span:nth-child(5)");
    private ILocator _ReviewAllContractedAlternativesButton => Page.GetByRole(AriaRole.Button, new() { Name = "Review all Contracted Alternatives" });
    private ILocator _DownloadBtn => Page.FrameLocator("#v4Container").Locator("#root > div:nth-child(2) > div > div > div > div > div > div > button:nth-child(1) > span > svg");
    private static readonly string[] ExpectedColumnsBeforeSavingChanges =
    {
        "PO Line Item #",
        "Original Product",
        "Original Item #",
        "Original Qty",
        "Recommendation Rank",
        "Alternative Product Name",
        "Alternative Item #",
        "Alternative Distributor",
        "Alternative Manufacturer",
        "Alternative Mfg #",
        "Allowed Operations",
        "Preferred Manufacturer"
    };
    private static readonly string[] ExpectedColumnsAfterSavingChanges =
    {
        "PO Line Item #",
        "Original Product",
        "Original Item #",
        "Original Qty",
        "Selected Alternative",
        "Alternative Supplier",
        "Alternative Item #",
        "Alternative Distributor",
        "Alternative Manufacturer",
        "Alternative Mfg #",
        "Action"
    };
    private static readonly string[] ExpectedSupplierLevelDownloadColumns =
    {
        "PO Line Item #",
        "Original Product",
        "Original Item #",
        "Original Qty",
        "Selected Alternative",
        "Alternative Item #",
        "Alternative Distributor",
        "Alternative Manufacturer",
        "Alternative Mfg #"
    };
    private ILocator _NewLineItemRow => Page.Locator("xpath=//tr[td[normalize-space()='2'] and .//input and .//select]").Last;
    private ILocator _ItemNumInputfield => _NewLineItemRow.Locator("td:nth-child(6) input").First;
    private ILocator _ItemDescriptionInputField => _NewLineItemRow.Locator("td:nth-child(7) input").First;
    private ILocator _GLCodeDropdown => Page.Locator("#AssignedGLCode_2_chosen").First;
    private ILocator _GLCodeOption => _GLCodeDropdown.Locator(".chosen-results li.active-result").First;
    private ILocator _UOMDropdown => _NewLineItemRow.Locator("select").Last;
    private ILocator _POSaveBtn => Page.Locator("#poHeaderIcons > div.headerIconsLeft > span:nth-child(1)");
    private ILocator _SupplierLevelDownloadBtn => Page.FrameLocator("#v4Container").Locator("#root > div:nth-child(2) > div > div > div> div > section > div > div > div > div > div > button > span > svg");

    public async Task ClickReviewAllContractedAlternativesButton()
    {
        await _ReviewAllContractedAlternativesButton.WaitForAsync(new()
        {
            State = WaitForSelectorState.Visible,
            Timeout = 30_000
        });
        await _ReviewAllContractedAlternativesButton.ClickAsync();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async Task ClickDownloadButton()
    {
        var download = await Page.RunAndWaitForDownloadAsync(async () =>
        {
            await _DownloadBtn.ClickAsync();
        });

        var suggestedFileName = download.SuggestedFilename;
        var downloadDirectory = Path.Combine(Path.GetTempPath(), "AlternativePanelDownloads");
        Directory.CreateDirectory(downloadDirectory);

        _downloadedFilePath = Path.Combine(downloadDirectory, suggestedFileName);
        await download.SaveAsAsync(_downloadedFilePath);
        _scenarioContext[DownloadedFilePathKey] = _downloadedFilePath;
    }

    public async Task ValidateDownloadedFileWithPanelData()
    {
        await ValidateDownloadedFileColumns(ExpectedColumnsBeforeSavingChanges);
    }

    public async Task ValidateDownloadedFileWithPanelDataAfterSavingChanges()
    {
        await ValidateDownloadedFileColumns(ExpectedColumnsAfterSavingChanges);
    }

    private async Task ValidateDownloadedFileColumns(IReadOnlyCollection<string> expectedColumns)
    {
        _downloadedFilePath ??= GetDownloadedFilePathFromScenario();
        _downloadedFilePath ??= GetLatestDownloadedFilePath();

        if (string.IsNullOrWhiteSpace(_downloadedFilePath))
            throw new PlaywrightException("Downloaded file path is empty. Click the download button before validating the file.");

        if (!File.Exists(_downloadedFilePath))
            throw new FileNotFoundException("Downloaded file was not found.", _downloadedFilePath);

        var extension = Path.GetExtension(_downloadedFilePath).ToLowerInvariant();
        var actualColumns = extension switch
        {
            ".xlsx" => ReadExcelHeader(_downloadedFilePath, expectedColumns),
            ".csv" => ReadCsvHeader(_downloadedFilePath, expectedColumns),
            _ => throw new PlaywrightException($"Unsupported downloaded file format '{extension}' for file '{_downloadedFilePath}'.")
        };

        foreach (var expectedColumn in expectedColumns)
        {
            if (!actualColumns.Any(column => string.Equals(column, expectedColumn, StringComparison.OrdinalIgnoreCase)))
            {
                throw new PlaywrightException(
                    $"Expected downloaded file to contain column '{expectedColumn}'. Actual columns: {string.Join(", ", actualColumns)}");
            }
        }

        await Task.CompletedTask;
    }

    private static List<string> ReadExcelHeader(string filePath, IReadOnlyCollection<string> expectedColumns)
    {
        using var workbook = new XLWorkbook(filePath);
        var worksheet = workbook.Worksheets.First();

        return worksheet.RowsUsed()
            .Select(row => row.CellsUsed()
                .Select(cell => cell.GetString().Trim())
                .Where(value => !string.IsNullOrWhiteSpace(value))
                .ToList())
            .OrderByDescending(columns => CountMatchingColumns(columns, expectedColumns))
            .FirstOrDefault()
            ?? new List<string>();
    }

    private static List<string> ReadCsvHeader(string filePath, IReadOnlyCollection<string> expectedColumns)
    {
        return File.ReadLines(filePath)
            .Select(line => line.Split(',')
                .Select(value => value.Trim().Trim('"'))
                .Where(value => !string.IsNullOrWhiteSpace(value))
                .ToList())
            .OrderByDescending(columns => CountMatchingColumns(columns, expectedColumns))
            .FirstOrDefault()
            ?? new List<string>();
    }

    private static int CountMatchingColumns(IReadOnlyCollection<string> columns, IReadOnlyCollection<string> expectedColumns)
    {
        return expectedColumns.Count(expectedColumn =>
            columns.Any(column => string.Equals(column, expectedColumn, StringComparison.OrdinalIgnoreCase)));
    }

    private string? GetDownloadedFilePathFromScenario()
    {
        if (_scenarioContext.TryGetValue(DownloadedFilePathKey, out string downloadedFilePath)
            && !string.IsNullOrWhiteSpace(downloadedFilePath))
        {
            return downloadedFilePath;
        }

        return null;
    }

    private static string? GetLatestDownloadedFilePath()
    {
        var downloadDirectory = Path.Combine(Path.GetTempPath(), "AlternativePanelDownloads");
        if (!Directory.Exists(downloadDirectory))
            return null;

        return Directory.GetFiles(downloadDirectory)
            .OrderByDescending(File.GetLastWriteTimeUtc)
            .FirstOrDefault();
    }

    public async Task AddAnotherLineItem()
    {
        await addLineItemButton.ClickAsync();
        await _NewLineItemRow.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30_000 });
        await _ItemNumInputfield.ClickAsync();
        await _ItemNumInputfield.FillAsync("24-Edge-T");
        await _ItemNumInputfield.PressAsync("Tab");
        await _ItemDescriptionInputField.FillAsync("JUMBO CASHWEWS TALL EDGE BOX");
        await _ItemDescriptionInputField.PressAsync("Tab");
        await SelectAnyGLCodeOptionAsync();
        await _UOMDropdown.SelectOptionAsync(new[] { new SelectOptionValue { Label = "CS" } });
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await _POSaveBtn.ClickAsync();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

    }

    private async Task SelectAnyGLCodeOptionAsync()
    {
        await _GLCodeDropdown.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30_000 });
        await _GLCodeDropdown.ClickAsync();
        await _GLCodeOption.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30_000 });
        await _GLCodeOption.ClickAsync();
    }

    public async Task SupplierLevelDownloadButton()
    {
        var download = await Page.RunAndWaitForDownloadAsync(async () =>
        {
            await _SupplierLevelDownloadBtn.ClickAsync();
        });

        var suggestedFileName = download.SuggestedFilename;
        var downloadDirectory = Path.Combine(Path.GetTempPath(), "AlternativePanelDownloads");
        Directory.CreateDirectory(downloadDirectory);

        _downloadedFilePath = Path.Combine(downloadDirectory, suggestedFileName);
        await download.SaveAsAsync(_downloadedFilePath);
        _scenarioContext[DownloadedFilePathKey] = _downloadedFilePath;
    }

    public async Task DownloadedFileWithPanelDataForSupplierLevelDownload()
    {
        await ValidateDownloadedFileText(SupplierLevelDownloadWarningText);
        await ValidateDownloadedFileColumns(ExpectedSupplierLevelDownloadColumns);
    }

    private async Task ValidateDownloadedFileText(string expectedText)
    {
        _downloadedFilePath ??= GetDownloadedFilePathFromScenario();
        _downloadedFilePath ??= GetLatestDownloadedFilePath();

        if (string.IsNullOrWhiteSpace(_downloadedFilePath))
            throw new PlaywrightException("Downloaded file path is empty. Click the download button before validating the file.");

        if (!File.Exists(_downloadedFilePath))
            throw new FileNotFoundException("Downloaded file was not found.", _downloadedFilePath);

        var extension = Path.GetExtension(_downloadedFilePath).ToLowerInvariant();
        var fileText = extension switch
        {
            ".xlsx" => ReadExcelText(_downloadedFilePath),
            ".csv" => string.Join(" ", File.ReadLines(_downloadedFilePath)),
            _ => throw new PlaywrightException($"Unsupported downloaded file format '{extension}' for file '{_downloadedFilePath}'.")
        };

        if (!NormalizeText(fileText).Contains(NormalizeText(expectedText)))
            throw new PlaywrightException($"Expected downloaded file to contain text '{expectedText}'. Actual text: {fileText}");

        await Task.CompletedTask;
    }

    private static string ReadExcelText(string filePath)
    {
        using var workbook = new XLWorkbook(filePath);
        var worksheet = workbook.Worksheets.First();

        return string.Join(" ", worksheet.CellsUsed().Select(cell => cell.GetString()));
    }

    private static string NormalizeText(string value)
    {
        return string.Join(" ", value.Split(Array.Empty<char>(), StringSplitOptions.RemoveEmptyEntries));
    }
}
