using Core.Enums;
using Core.Extensions;
using Core.Interfaces.Services;
using Core.Options;
using Microsoft.Extensions.Options;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System.Text.RegularExpressions;
using OpenQA.Selenium.Support.Extensions;

namespace Core.Services;

public class SeleniumService : ISeleniumService
{
    public bool IsInitiated { get; protected set; }
    public IWebDriver WebDriver { get; protected set; }
    public WebDriverWait Wait { get; protected set; }
    public string SubDownloadFolder { get; private set; }

    private readonly IOptions<SeleniumOptions> _options;

    public SeleniumService(IOptions<SeleniumOptions> options)
    {
        _options = options;
        SubDownloadFolder = DateTime.Now.ToFileTime().ToString();
    }

    public SeleniumOptions SeleniumOptions => _options.Value;

    private string DefaultDownloadFolder =>
        !SeleniumOptions.DefaultDownloadFolder.ToUpper().Contains("%TEMP%") &&
        Path.IsPathFullyQualified(SeleniumOptions.DefaultDownloadFolder)
            ? SeleniumOptions.DefaultDownloadFolder
            : SeleniumOptions.DefaultDownloadFolder.ToUpper().Contains("%TEMP%")
                ? SeleniumOptions.DefaultDownloadFolder.Replace("%TEMP%", Path.GetTempPath()).Replace("%temp%", Path.GetTempPath())
                : Path.Combine(Path.GetTempPath(), "SeleniumDownloads");

    public string DownloadFolder => Regex.Replace(Path.Combine(DefaultDownloadFolder, SubDownloadFolder), @"\\+", "\\");

    public void ThrowExceptionIfNotInitiated()
    {
        if (!IsInitiated)
            throw new Exception($"Selenium WebDriver was not initiated, please call {nameof(Init)} method before use any other method.");
    }

    public void Init(BrowserEnum browser, bool headless = true)
    {
        if (!Directory.Exists(DownloadFolder))
            Directory.CreateDirectory(DownloadFolder);

        WebDriver = browser.CreateWebDriver(headless, DownloadFolder);
        Wait = new WebDriverWait(WebDriver, TimeSpan.FromSeconds(30));
        if (!headless)
            WebDriver.Manage().Window.Maximize();
        IsInitiated = true;
    }

    public string GetUrl()
    {
        ThrowExceptionIfNotInitiated();
        return WebDriver.Url;
    }

    public void GoToUrl(string url)
    {
        ThrowExceptionIfNotInitiated();
        GoToUrl(url.ToUrl());
    }

    public void GoToUrl(Uri url)
    {
        ThrowExceptionIfNotInitiated();
        if (url.IsWellFormedOriginalString())
        {
            WebDriver.Navigate().GoToUrl(url);
        }
    }



    public bool UrlContais(string routePath)
    {
        ThrowExceptionIfNotInitiated();
        return Wait.Until(ExpectedConditions.UrlContains(routePath));
    }

    public bool TitleContains(string pageTitle)
    {
        ThrowExceptionIfNotInitiated();
        return Wait.Until(ExpectedConditions.TitleContains(pageTitle));
    }

    public void ClickLinkByText(string linkText)
    {
        ThrowExceptionIfNotInitiated();
        var link = Wait.Until(ExpectedConditions.ElementIsVisible(By.LinkText(linkText)));
        link.Click();
    }

    public void ClickElementById(string elementId)
    {
        ThrowExceptionIfNotInitiated();
        var botao = Wait.Until(ExpectedConditions.ElementIsVisible(By.Id(elementId)));
        botao.Click();
    }

    public void ClickElementByXPath(string xPath)
    {
        ThrowExceptionIfNotInitiated();
        var element = Wait.Until(ExpectedConditions.ElementIsVisible(By.XPath(xPath)));
        element.Click();
    }

    public void ClickSubmitButton()
    {
        ThrowExceptionIfNotInitiated();
        var element = Wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//button[@type='submit']")));
        element.Click();
    }

    public void ClickSubmitInput()
    {
        ThrowExceptionIfNotInitiated();
        var element = Wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//input[@type='submit']")));
        element.Click();
    }

    public async Task<FileInfo?> ClickAndDownloadByAsync(By by)
    {
        ThrowExceptionIfNotInitiated();

        var previewFiles = Directory.GetFiles(DownloadFolder)
            ?.Select(file => new FileInfo(file));

        var element = Wait.Until(ExpectedConditions.ElementIsVisible(by));
        element.Click();

        FileInfo? file = null;
        IEnumerable<FileInfo> filesNow = new List<FileInfo>();
        var retry = 30;
        do
        {
            await Task.Delay(TimeSpan.FromSeconds(1));
            filesNow = Directory.GetFiles(DownloadFolder)
                ?.Select(file => new FileInfo(file));
            file = filesNow
                .FirstOrDefault(file =>
                    !file.Extension.ToLower().Contains("tmp")
                    && !file.Extension.ToLower().Contains("crdownload")
                    && !previewFiles.Any(oldf =>
                        oldf.Name.Contains(file.Name)));

            //File download not started
            if (!filesNow.Any(file => previewFiles.All(oldf => !oldf.Name.Contains(file.Name))))
            {
                retry--;
            }

        } while (file == null && retry > 0);

        return file;
    }

    public void SubmitForm()
    {
        ThrowExceptionIfNotInitiated();
        var element = Wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//form")));
        element.Submit();
    }

    public IWebElement GetElementByClassName(string className)
    {
        ThrowExceptionIfNotInitiated();
        return Wait.Until(ExpectedConditions.ElementExists(By.ClassName(className)));
    }

    public IWebElement GetElementByXPath(string xPath)
    {
        ThrowExceptionIfNotInitiated();
        return Wait.Until(ExpectedConditions.ElementExists(By.XPath(xPath)));
    }

    public IWebElement GetElementBy(By by)
    {
        ThrowExceptionIfNotInitiated();
        return Wait.Until(ExpectedConditions.ElementExists(by));
    }

    public IWebElement GetElementById(string id)
    {
        ThrowExceptionIfNotInitiated();
        return Wait.Until(ExpectedConditions.ElementExists(By.Id(id)));
    }

    public IWebElement GetParent(IWebElement childElement)
    {
        ThrowExceptionIfNotInitiated();
        return childElement.FindElement(By.XPath("parent::*"));
    }

    public bool ChildExistsById(IWebElement parentElement, string id)
    {
        ThrowExceptionIfNotInitiated();
        try
        {
            parentElement.FindElement(By.Id(id));
            return true;
        }
        catch (NoSuchElementException)
        {
            return false;
        }
    }

    public bool ChildExistsByXPath(IWebElement parentElement, string xPath)
    {
        ThrowExceptionIfNotInitiated();
        try
        {
            parentElement.FindElement(By.XPath(xPath));
            return true;
        }
        catch (NoSuchElementException)
        {
            return false;
        }
    }

    public bool ChildExistsBy(IWebElement parentElement, By by)
    {
        ThrowExceptionIfNotInitiated();
        try
        {
            parentElement.FindElement(by);
            return true;
        }
        catch (NoSuchElementException)
        {
            return false;
        }
    }

    public IWebElement? GetChildElementByXPath(IWebElement parentElement, string xPath)
    {
        if (ChildExistsByXPath(parentElement, xPath))
        {
            return parentElement.FindElement(By.XPath(xPath));
        }
        return null;
    }

    public IWebElement? GetChildElementBy(IWebElement parentElement, By by)
    {
        if (ChildExistsBy(parentElement, by))
        {
            return parentElement.FindElement(by);
        }
        return null;
    }

    public IEnumerable<IWebElement>? GetChildElementsBy(IWebElement parentElement, By by)
    {
        if (ChildExistsBy(parentElement, by))
        {
            return parentElement.FindElements(by);
        }
        return null;
    }

    public void TypeTextOnElementById(string id, string value)
    {
        ThrowExceptionIfNotInitiated();
        var campo = Wait.Until(ExpectedConditions.ElementIsVisible(By.Id(id)));
        campo.SendKeys(value);
    }

    public void TypeTextOnElementByXPath(string xPath, string value)
    {
        ThrowExceptionIfNotInitiated();
        var campo = Wait.Until(ExpectedConditions.ElementIsVisible(By.XPath(xPath)));
        campo.SendKeys(value);
    }

    public void TypeTextOnInputByName(string inputName, string value)
    {
        ThrowExceptionIfNotInitiated();
        var campo = Wait.Until(ExpectedConditions.ElementIsVisible(By.XPath($"//input[@name='{inputName}']")));
        campo.SendKeys(value);
    }

    public void TypeTextOnTextareaByName(string textareaName, string value)
    {
        ThrowExceptionIfNotInitiated();
        var campo = Wait.Until(ExpectedConditions.ElementIsVisible(By.XPath($"//textarea[@name='{textareaName}']")));
        campo.SendKeys(value);
    }

    public void SetSelectValueById(string id, string value)
    {
        ThrowExceptionIfNotInitiated();
        var campo = Wait.Until(ExpectedConditions.ElementIsVisible(By.Id(id)));
        var selectElement = new SelectElement(campo);
        selectElement.SelectByValue(value);
    }

    public void SetSelectValueByXPath(string xPath, string value)
    {
        ThrowExceptionIfNotInitiated();
        var campo = Wait.Until(ExpectedConditions.ElementIsVisible(By.XPath(xPath)));
        var selectElement = new SelectElement(campo);
        selectElement.SelectByValue(value);
    }

    public void SetSelectValueByName(string name, string value)
    {
        ThrowExceptionIfNotInitiated();
        var campo = Wait.Until(ExpectedConditions.ElementIsVisible(By.XPath($"//select[@name='{name}']")));
        var selectElement = new SelectElement(campo);
        selectElement.SelectByValue(value);
    }

    public string GetSelectValueByName(string name)
    {
        ThrowExceptionIfNotInitiated();
        var campo = Wait.Until(ExpectedConditions.ElementIsVisible(By.XPath($"//select[@name='{name}']")));
        var selectElement = new SelectElement(campo);
        return selectElement.SelectedOption.GetAttribute("value");
    }

    public string GetElementTextByClassName(string className)
    {
        ThrowExceptionIfNotInitiated();
        return Wait.Until(ExpectedConditions.ElementIsVisible(By.ClassName(className))).Text;
    }

    public string GetElementTextById(string id)
    {
        ThrowExceptionIfNotInitiated();
        return Wait.Until(ExpectedConditions.ElementIsVisible(By.Id(id))).Text;
    }

    public string GetElementTextByXPath(string xPath)
    {
        ThrowExceptionIfNotInitiated();
        return Wait.Until(ExpectedConditions.ElementIsVisible(By.XPath(xPath))).Text;
    }

    public string GetElementAttributeValueById(string id)
    {
        ThrowExceptionIfNotInitiated();
        return Wait.Until(ExpectedConditions.ElementIsVisible(By.Id(id)))
            .GetAttribute("value");
    }

    public string GetElementAttributeValueByXPath(string xPath)
    {
        ThrowExceptionIfNotInitiated();
        return Wait.Until(ExpectedConditions.ElementIsVisible(By.XPath(xPath)))
            .GetAttribute("value");
    }

    public IEnumerable<IWebElement> GetElementsByClassName(string className)
    {
        ThrowExceptionIfNotInitiated();
        return Wait.Until(ExpectedConditions.PresenceOfAllElementsLocatedBy(By.ClassName(className)));
    }

    public IEnumerable<IWebElement> GetElementsByXPath(string xPath)
    {
        ThrowExceptionIfNotInitiated();
        return Wait.Until(ExpectedConditions.PresenceOfAllElementsLocatedBy(By.XPath(xPath)));
    }

    public bool ElementExistsById(string id)
    {
        ThrowExceptionIfNotInitiated();
        return ElementExists(By.Id(id));
    }

    public bool ElementExistsByLinkText(string linkText)
    {
        ThrowExceptionIfNotInitiated();
        Wait.Until(ExpectedConditions.ElementIsVisible(By.LinkText(linkText)));
        return ElementExists(By.LinkText(linkText));
    }

    public bool ElementExistsByXPath(string xPath)
    {
        ThrowExceptionIfNotInitiated();
        return ElementExists(By.XPath(xPath));
    }

    public bool ElementExistsByClassName(string className)
    {
        ThrowExceptionIfNotInitiated();
        return ElementExists(By.ClassName(className));
    }

    public void NavigateBack(int times = 1)
    {
        ThrowExceptionIfNotInitiated();
        for (var i = 0; i < times; i++)
        {
            WebDriver.Navigate().Back();
        }
    }

    public string TakeScreenShot(string nome)
    {
        ThrowExceptionIfNotInitiated();
        return SaveScreenShot(WebDriver.TakeScreenshot(), string.Format("{0}_" + nome + ".png", DateTime.Now.ToFileTime()));
    }

    public void SendKey(string key)
    {
        Actions action = new Actions(WebDriver);
        action.SendKeys(key);
    }

    private string SaveScreenShot(Screenshot screenshot, string fileName)
    {
        ThrowExceptionIfNotInitiated();
        var filePath = Path.Combine(
            !string.IsNullOrEmpty(SeleniumOptions.FolderPath?.Trim()) ? SeleniumOptions.FolderPath : Path.GetTempPath(),
            !string.IsNullOrEmpty(SeleniumOptions.FolderPicture) ? SeleniumOptions.FolderPicture : "SeleniumPictures",
            fileName);
        if (!Directory.Exists(filePath.Replace(Path.GetFileName(filePath), "")))
            Directory.CreateDirectory(filePath.Replace(Path.GetFileName(filePath), ""));
        screenshot.SaveAsFile(filePath);
        return filePath;
    }

    private bool ElementExists(By by)
    {
        ThrowExceptionIfNotInitiated();
        try
        {
            Wait.Until(ExpectedConditions.ElementIsVisible(by));
            return true;
        }
        catch (Exception) { }

        return false;
    }

    public void Dispose()
    {
        if (IsInitiated)
        {
            WebDriver?.Quit();
            WebDriver?.Dispose();
            IsInitiated = false;

            if (Directory.Exists(DownloadFolder))
            {
                try
                {
                    Directory.Delete(DownloadFolder, true);
                }
                catch (Exception e)
                {
                }
            }
        }
    }
}