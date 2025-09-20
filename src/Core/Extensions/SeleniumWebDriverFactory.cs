using Core.Enums;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using System.Text.RegularExpressions;

namespace Core.Extensions;

public static class SeleniumWebDriverFactory
{
    public static IWebDriver CreateWebDriver(this BrowserEnum browser, bool headless, string? downloadDirectory = null)
    {
        if (!string.IsNullOrEmpty(downloadDirectory) && Regex.IsMatch(downloadDirectory, @"\\+"))
        {
            var paths = downloadDirectory.Split(Path.DirectorySeparatorChar)
                .Where(x => !string.IsNullOrEmpty(x));
            downloadDirectory = string.Join(@"\", paths);
        }

        IWebDriver webDriver = null;

        switch (browser)
        {
            case BrowserEnum.GoogleChrome:
                if (!File.Exists("C:\\Program Files (x86)\\Google\\Chrome\\Application\\chrome.exe")
                    && !File.Exists("C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe"))
                {
                    return BrowserEnum.MicrosoftEdge.CreateWebDriver(headless);
                }

                var chromeOptions = new ChromeOptions();
                if (headless)
                    chromeOptions.AddArgument("--headless");

                chromeOptions.AddUserProfilePreference("disable-popup-blocking", true);
                chromeOptions.AddArgument("--window-size=1920,1080");
                chromeOptions.AddArgument("--allow-running-insecure-content");
                chromeOptions.AddArgument("--unsafely-treat-insecure-origin-as-secure=https://outlook.office365.com");

                if (!string.IsNullOrEmpty(downloadDirectory))
                {
                    chromeOptions.AddUserProfilePreference("plugins.always_open_pdf_externally", true);
                    chromeOptions.AddUserProfilePreference("download.default_directory", downloadDirectory);
                    chromeOptions.AddUserProfilePreference("download.prompt_for_download", false);
                    chromeOptions.AddUserProfilePreference("download.directory_upgrade", true);
                    chromeOptions.AddUserProfilePreference("safebrowsing.enabled", true);
                }

                webDriver = new ChromeDriver(chromeOptions);
                break;
            case BrowserEnum.MozillaFireFox:
                if (!File.Exists("C:\\Program Files (x86)\\Mozilla Firefox\\firefox.exe")
                    && !File.Exists("C:\\Program Files\\Mozilla Firefox\\firefox.exe"))
                {
                    return BrowserEnum.MicrosoftEdge.CreateWebDriver(headless);
                }

                var firefoxOptions = new FirefoxOptions();
                if (headless)
                    firefoxOptions.AddArgument("--headless");

                if (!string.IsNullOrEmpty(downloadDirectory))
                {
                    firefoxOptions.SetPreference("browser.download.folderList", 2);
                    firefoxOptions.SetPreference("browser.download.dir", downloadDirectory);
                    firefoxOptions.SetPreference("browser.download.useDownloadDir", true);
                    firefoxOptions.SetPreference("pdfjs.disabled", true);
                    firefoxOptions.SetPreference("browser.helperApps.neverAsk.saveToDisk", "application/pdf,application/vnd");
                }

                webDriver = new FirefoxDriver(firefoxOptions);
                break;
            default:
                var edgeOptions = new EdgeOptions();
                if (headless)
                    edgeOptions.AddArgument("--headless");

                edgeOptions.AddUserProfilePreference("disable-popup-blocking", "true");

                if (!string.IsNullOrEmpty(downloadDirectory) && Uri.IsWellFormedUriString(downloadDirectory, UriKind.Absolute))
                {
                    edgeOptions.AddUserProfilePreference("download.default_directory", downloadDirectory);
                }

                webDriver = new EdgeDriver(edgeOptions);
                break;
        }

        return webDriver;
    }
}