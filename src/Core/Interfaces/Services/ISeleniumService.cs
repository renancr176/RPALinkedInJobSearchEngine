using Core.Enums;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Core.Interfaces.Services;

public interface ISeleniumService : IDisposable
{
    IWebDriver WebDriver { get; }
    WebDriverWait Wait { get; }
    public bool IsInitiated { get; }
    string DownloadFolder { get; }
    /// <summary>
    /// Init Selenium WebDriver, call this method once before use any other method.
    /// </summary>
    /// <param name="browser">The default browser is Microsoft Edge, if the chosen browser is not installed, Microsoft Edge will be used instead.</param>
    /// <param name="headless">Determines whether the browser will open or not.</param>
    void Init(BrowserEnum browser, bool headless = true);
    string GetUrl();
    void GoToUrl(string url);
    bool UrlContais(string routePath);
    bool TitleContains(string pageTitle);
    void ClickLinkByText(string linkText);
    void ClickElementById(string elementId);
    void ClickElementByXPath(string xPath);
    void ClickSubmitButton();
    void ClickSubmitInput();
    Task<FileInfo?> ClickAndDownloadByAsync(By by);
    void SubmitForm();
    IWebElement GetElementByClassName(string className);
    IWebElement GetElementByXPath(string xPath);
    IWebElement GetElementBy(By by);
    IWebElement GetElementById(string id);
    IWebElement GetParent(IWebElement childElement);
    bool ChildExistsById(IWebElement parentElement, string id);
    bool ChildExistsByXPath(IWebElement parentElement, string xPath);
    bool ChildExistsBy(IWebElement parentElement, By by);
    IWebElement? GetChildElementByXPath(IWebElement parentElement, string xPath);
    IWebElement? GetChildElementBy(IWebElement parentElement, By by);
    IEnumerable<IWebElement>? GetChildElementsBy(IWebElement parentElement, By by);
    void TypeTextOnElementById(string id, string value);
    void TypeTextOnElementByXPath(string xPath, string value);
    void TypeTextOnInputByName(string inputName, string value);
    void TypeTextOnTextareaByName(string textareaName, string value);
    void SetSelectValueById(string id, string value);
    void SetSelectValueByXPath(string xPath, string value);
    void SetSelectValueByName(string name, string value);
    string GetSelectValueByName(string name);
    string GetElementTextByClassName(string className);
    string GetElementTextById(string id);
    string GetElementTextByXPath(string xPath);
    string GetElementAttributeValueById(string id);
    string GetElementAttributeValueByXPath(string xPath);
    IEnumerable<IWebElement> GetElementsByClassName(string className);
    IEnumerable<IWebElement> GetElementsByXPath(string className);
    bool ElementExistsById(string id);
    bool ElementExistsByLinkText(string linkText);
    bool ElementExistsByXPath(string xPath);
    bool ElementExistsByClassName(string className);
    void NavigateBack(int times = 1);
    string TakeScreenShot(string nome);

    void SendKey(string key);
}