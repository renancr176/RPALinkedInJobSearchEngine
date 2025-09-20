using Core.Enums;
using Core.Interfaces.Services;
using Core.Models;
using Data.DbContexts.MainContext.Interfaces.Repositories;
using Microsoft.Extensions.Options;
using RPALinkedInJobSearchEngine.Enums;
using RPALinkedInJobSearchEngine.Interfaces.Services;
using RPALinkedInJobSearchEngine.Options;

namespace RPALinkedInJobSearchEngine.Services;

public class LinkedInService : ILinkedInService
{
    private readonly ILogService _logService;
    private readonly ISeleniumService _seleniumService;
    private readonly IQuestionResponseRepository _questionResponseRepository;
    private readonly IOptions<LinkedInOptions> _linkedInOptions;

    public LinkedInService(ILogService logService,
        ISeleniumService seleniumService,
        IQuestionResponseRepository questionResponseRepository,
        IOptions<LinkedInOptions> linkedInOptions)
    {
        _logService = logService;
        _seleniumService = seleniumService;
        _questionResponseRepository = questionResponseRepository;
        _linkedInOptions = linkedInOptions;
    }

    private LinkedInOptions LinkedInOptions => _linkedInOptions.Value;
    public bool IsAuthenticated { get; private set; } = false;

    #region Privates

    private async Task LoginAsync()
    {
        if (!_seleniumService.IsInitiated)
        {
            var headless = true;
#if DEBUG
            headless = false;
#endif
            _seleniumService.Init(BrowserEnum.GoogleChrome, headless);

            await _logService.LogAsync(new LogModel("Iniating browser.", LogLevelEnum.INFO));
        }

        if (!IsAuthenticated)
        {
            _seleniumService.GoToUrl(LinkedInOptions.Url);
            if (_seleniumService.UrlContais(LinkedInOptions.Url))
            {
                await _logService.LogAsync(new LogModel("Trying to login.", LogLevelEnum.INFO));
                switch (LinkedInOptions.LoginType)
                {
                    case LinkedInLoginTypeEnum.Default:
                        break;
                    case LinkedInLoginTypeEnum.Google:
                        break;
                    case LinkedInLoginTypeEnum.Microsoft:
                        break;
                }
            }
        }
    }

    #endregion

    public async Task JobSearchAsync()
    {
        try
        {
            await LoginAsync();
        }
        catch (Exception e)
        {
            await _logService.LogAsync(e);

            if (_seleniumService.IsInitiated)
                _seleniumService.Dispose();
        }
    }
}