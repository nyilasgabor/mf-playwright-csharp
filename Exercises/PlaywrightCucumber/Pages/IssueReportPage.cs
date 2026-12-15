namespace PlaywrightCucumber.Pages;

/// <summary>The Digital Bank issue report form (Page Object).</summary>
public class IssueReportPage
{
    public const string Url = "https://testautomation.masterfield.hu/issuereportform/Hibabejelento.html";

    private readonly IPage _page;

    public IssueReportPage(IPage page) => _page = page;

    // different locator strategies: CSS id, placeholder, label, XPath, test id
    public ILocator Name => _page.Locator("#user-name");
    public ILocator Phone => _page.GetByPlaceholder("Telefonszám");
    public ILocator Email => _page.GetByLabel("E-mail cím: *");
    public ILocator Description => _page.Locator("//textarea[@id='description']");
    public ILocator PrivacyStatement => _page.Locator("#privacy-policy");
    public ILocator ValidationSource => _page.Locator("#div1");
    public ILocator ValidationTarget => _page.Locator("#base1");
    public ILocator SubmitButton => _page.GetByTestId("bekuldes");

    public async Task OpenAsync() => await _page.GotoAsync(Url);

    public async Task FillRequiredFieldsAsync()
    {
        await Name.FillAsync("John Tester");
        await Phone.FillAsync("+36301234567");
        await Email.FillAsync("john.tester@example.com");
        await Description.FillAsync("The balance is not shown after login.");
    }

    public async Task DragAndDropValidationAsync(ILocator? source = null) =>
        await (source ?? ValidationSource).DragToAsync(ValidationTarget);
}
