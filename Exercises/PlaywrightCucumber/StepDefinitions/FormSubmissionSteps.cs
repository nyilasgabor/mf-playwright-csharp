using PlaywrightCucumber.Pages;
using PlaywrightCucumber.Support;
using static Microsoft.Playwright.Assertions;

namespace PlaywrightCucumber.StepDefinitions;

/// <summary>The implementation of the steps of Ex28_FormSubmission.feature (glue code).</summary>
[Binding]
public class FormSubmissionSteps
{
    private readonly PlaywrightWorld _world;
    private IssueReportPage _form = null!;

    public FormSubmissionSteps(PlaywrightWorld world) => _world = world;

    [Given("I open the Digital Bank issue report page")]
    public async Task IOpenTheIssueReportPage()
    {
        _form = new IssueReportPage(_world.Page);
        await _form.OpenAsync();
        await Expect(_world.Page.Locator("h1")).ToContainTextAsync("hibabejelentő oldal");
    }

    [Given("the {string} button is disabled")]
    public async Task TheButtonIsDisabled(string buttonText)
    {
        await Expect(_form.SubmitButton).ToHaveTextAsync(buttonText);
        await Expect(_form.SubmitButton).ToBeDisabledAsync();
    }

    [When("I fill in the required fields")]
    public async Task IFillInTheRequiredFields() => await _form.FillRequiredFieldsAsync();

    [When("I accept the privacy statement")]
    public async Task IAcceptThePrivacyStatement()
    {
        await _form.PrivacyStatement.CheckAsync();
        await Expect(_form.PrivacyStatement).ToBeCheckedAsync();
    }

    [When("I complete the drag and drop validation")]
    public async Task ICompleteTheDragAndDropValidation()
    {
        await _form.DragAndDropValidationAsync();
        await Expect(_form.ValidationTarget).ToContainTextAsync("sikeres");
    }

    // Exercise 28/b – intentionally wrong locator (non-existent element) → the step fails with a timeout
    [When("I complete the drag and drop validation using a wrong locator")]
    public async Task ICompleteTheDragAndDropValidationUsingAWrongLocator()
    {
        var wrongSource = _world.Page.Locator("#div1-WRONG");
        await wrongSource.DragToAsync(_form.ValidationTarget, new() { Timeout = 3000 });
    }

    [Then("the {string} button is enabled")]
    public async Task TheButtonIsEnabled(string buttonText)
    {
        await Expect(_form.SubmitButton).ToHaveTextAsync(buttonText);
        await Expect(_form.SubmitButton).ToBeEnabledAsync();
    }
}
