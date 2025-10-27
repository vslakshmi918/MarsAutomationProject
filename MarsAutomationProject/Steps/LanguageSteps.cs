//using MarsAutomationProject.Pages;
//using OpenQA.Selenium;
//using OpenQA.Selenium.Support.UI;
//using Reqnroll;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace MarsAutomationProject.Steps
//{
//    [Binding, Scope(Feature = "Manage Languages")]
//    public class LanguageSteps
//    {
//        private readonly IWebDriver _driver;
//        private readonly LanguagePage _languagePage;
//        private readonly SignInPage _signInPage;

//        public LanguageSteps(ScenarioContext scenarioContext)
//        {
//            _driver = (IWebDriver)scenarioContext["WebDriver"];
//            _languagePage = new LanguagePage(_driver);
//            _signInPage = new SignInPage(_driver);
//        }

//        #region Login Steps
//        [Given(@"I navigate to the login page")]
//        public void GivenINavigateToTheLoginPage()
//        {
//            _signInPage.GoToLoginPage("http://localhost:5003"); // Update with actual app URL
//            _signInPage.ClickSignIn();
//        }

//        [Given(@"I login with email ""([^""]*)"" and password ""([^""]*)""")]
//        public void GivenILoginWithEmailAndPassword(string email, string password)
//        {
//            _signInPage.Login(email, password);
//        }

//        [Given(@"I am on the Home page")]
//        public void GivenIAmOnTheHomePage()
//        {
//            new WebDriverWait(_driver, TimeSpan.FromSeconds(5)).Until(d => d.Url.Contains("/Account/Profile"));
//            Assert.That(_driver.Url, Does.Contain("/Account/Profile"), "Login failed - not on Dashboard");
//        }
//        #endregion

//        #region Add Language Steps
//        [When(@"I click on the Add New button")]
//        public void WhenIClickOnTheAddNewButton()
//        {
//            _languagePage.ClickAddNew();
//        }

//        [Then(@"I should see the Add Language form")]
//        public void ThenIShouldSeeTheAddLanguageForm()
//        {
//            Assert.That(_languagePage.IsAddLanguageFormVisible(), Is.True, "Add Language form is not visible.");
//        }

//        [When(@"I enter ""(.*)"" as the language name and ""(.*)"" as the language level")]
//        public void WhenIEnterAsTheLanguageName(string language, string level)
//        {
//            _languagePage.EnterLanguageName(language, level);
//            // _languagePage.SelectLanguageLevel(level);
//        }

//        [When(@"I click ""(.*)"" as the language level")]
//        public void WhenIClickAsTheLanguageLevel(string level)
//        {
//            _languagePage.SelectLanguageLevel(level);
//        }

//        [When(@"I click on the Add button")]
//        public void WhenIClickOnTheAddButton()
//        {
//            _languagePage.ClickAdd();
//        }

//        [Then(@"the language ""(.*)"" with level ""(.*)"" should be listed in my languages")]
//        public void ThenTheLanguageShouldBeListed(string language, string level)
//        {
//            var isListed = _languagePage.IsLanguageAdded(language, level);
//            Assert.That(isListed, $"The language '{language}' with level '{level}' was not added to the list");
//        }
//        #endregion

//        #region Edit Language Steps
//        [When(@"user edits Language ""(.*)"" and Language Level ""(.*)""")]
//        public void WhenUserEditsLanguageAndLevel(string language, string level)
//        {
//            _languagePage.EditLanguage(language, level);
//        }

//        [Then(@"edited language ""(.*)"" with level ""(.*)"" should be updated in my languages")]
//        public void ThenEditedTheLanguageShouldBeEdited(string language, string level)
//        {
//            Assert.That(_languagePage.IsLanguageAdded(language, level),
//                $"The language '{language}' with level '{level}' was not updated correctly");
//        }

//        [Then(@"the language ""(.*)"" with level ""(.*)"" should be updated in my languages")]
//        public void ThenTheLanguageShouldBeEdited(string language, string level)
//        {
//            Assert.That(_languagePage.IsLanguageAdded(language, level),
//                $"The language '{language}' with level '{level}' was not updated correctly");
//        }
//        #endregion

//        #region Delete Language Steps
//        [When(@"user deletes the Language ""(.*)""")]
//        public void WhenUserDeletesTheLanguage(string language)
//        {
//            _languagePage.DeleteLanguage(language);
//        }

//        [Then(@"the language ""(.*)"" with level ""(.*)"" should be deleted from my languages")]
//        public void ThenTheLanguageShouldBeDeleted(string language, string level)
//        {
//            Assert.That(!_languagePage.IsLanguageListed(language, level),
//                $"The language '{language}' was not deleted from the list");
//        }
//        #endregion

//        #region Duplicate / Empty Add Steps
//        [Then(@"I should see an error message ""(.*)""")]
//        public void ThenIShouldSeeAnErrorMessage(string message)
//        {
//            Assert.That(_languagePage.IsErrorMessageDisplayed(message),
//                $"Expected error message '{message}' was not displayed");
//        }

//        [Then(@"Adding without language is unsuccessful")]
//        public void ThenAddingWithoutLanguageIsUnsuccessful()
//        {
//            Assert.That(_languagePage.IsErrorMessageDisplayed("Please enter language"),
//                "Expected error for empty language input was not displayed");
//        }
//        #endregion
//    }
//}

using MarsAutomationProject.Pages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Reqnroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarsAutomationProject.Steps
{
    [Binding, Scope(Feature = "Manage Languages")]
    public class LanguageSteps
    {
        private readonly IWebDriver _driver;
        private readonly LanguagePage _languagePage;
        private readonly SignInPage _signInPage;

        public LanguageSteps(ScenarioContext scenarioContext)
        {
            _driver = (IWebDriver)scenarioContext["WebDriver"];
            _languagePage = new LanguagePage(_driver);
            _signInPage = new SignInPage(_driver);
        }

        #region Login Steps
        [Given(@"I navigate to the login page")]
        public void GivenINavigateToTheLoginPage()
        {
            _signInPage.GoToLoginPage("http://localhost:5003");
            _signInPage.ClickSignIn();
        }

        [Given(@"I login with email ""([^""]*)"" and password ""([^""]*)""")]
        public void GivenILoginWithEmailAndPassword(string email, string password)
        {
            _signInPage.Login(email, password);
        }

        [Given(@"I am on the Home page")]
        public void GivenIAmOnTheHomePage()
        {
            new WebDriverWait(_driver, TimeSpan.FromSeconds(5))
                .Until(d => d.Url.Contains("/Account/Profile"));
            Assert.That(_driver.Url, Does.Contain("/Account/Profile"),
                "Login failed - not on Dashboard");
        }
        #endregion

        #region Setup Steps (for independent tests)
        [Given(@"I have added language ""(.*)"" with level ""(.*)""")]
        public void GivenIHaveAddedLanguageWithLevel(string language, string level)
        {
            _languagePage.ClickAddNew();
            _languagePage.EnterLanguageName(language, level);
            _languagePage.ClickAdd();

            // Wait for the language to be added
            Thread.Sleep(1000); // Replace with explicit wait in production

            // Verify it was added successfully
            var isAdded = _languagePage.IsLanguageAdded(language, level);
            Assert.That(isAdded,
                $"Failed to set up test data: Language '{language}' with level '{level}' was not added");
        }
        #endregion

        #region Add Language Steps
        [When(@"I click on the Add New button")]
        public void WhenIClickOnTheAddNewButton()
        {
            _languagePage.ClickAddNew();
        }

        [When(@"I enter ""(.*)"" as the language name and ""(.*)"" as the language level")]
        public void WhenIEnterAsTheLanguageNameAndLevel(string language, string level)
        {
            _languagePage.EnterLanguageNameAndLevel(language, level);
        }

        [When(@"I click on the Add button")]
        public void WhenIClickOnTheAddButton()
        {
            _languagePage.ClickAdd();
        }

        [Then(@"the language ""(.*)"" with level ""(.*)"" should be listed in my languages")]
        public void ThenTheLanguageShouldBeListed(string language, string level)
        {
            // Wait for the language to appear
            Thread.Sleep(1000); // Replace with explicit wait in production

            var isListed = _languagePage.IsLanguageAdded(language, level);
            Assert.That(isListed,
                $"The language '{language}' with level '{level}' was not added to the list");
        }
        #endregion

        #region Edit Language Steps
        [When(@"I edit the language ""(.*)"" to ""(.*)"" with level ""(.*)""")]
        public void WhenIEditTheLanguageToWithLevel(string originalLanguage, string newLanguage, string newLevel)
        {
            _languagePage.EnterLanguageNameAndLevel(originalLanguage, newLanguage, newLevel);
        }

        [Then(@"the language ""(.*)"" should not be listed")]
        public void ThenTheLanguageShouldNotBeListed(string language)
        {
            // Wait for the page to update
            Thread.Sleep(1000); // Replace with explicit wait in production

            var isListed = _languagePage.IsLanguageListed(language);
            Assert.That(!isListed,
                $"The language '{language}' should not be listed but it still appears");
        }
        #endregion

        #region Delete Language Steps
        [When(@"I delete the language ""(.*)""")]
        public void WhenIDeleteTheLanguage(string language)
        {
            _languagePage.DeleteLanguage(language);
        }

        [Then(@"the language ""(.*)"" should not be listed in my languages")]
        public void ThenTheLanguageShouldNotBeListedInMyLanguages(string language)
        {
            // Wait for deletion to complete
            Thread.Sleep(1000); // Replace with explicit wait in production

            var isListed = _languagePage.IsLanguageListed(language);
            Assert.That(!isListed,
                $"The language '{language}' should have been deleted but is still in the list");
        }
        #endregion

        #region Validation Steps
        [Then(@"I should see an error message ""(.*)""")]
        public void ThenIShouldSeeAnErrorMessage(string expectedMessage)
        {
            // Wait for error message to appear
            Thread.Sleep(500); // Replace with explicit wait in production

            var isErrorDisplayed = _languagePage.IsErrorMessageDisplayed(expectedMessage);
            Assert.That(isErrorDisplayed,
                $"Expected error message containing '{expectedMessage}' was not displayed");
        }

        [Then(@"I should see an error message indicating language name is required")]
        public void ThenIShouldSeeAnErrorMessageIndicatingLanguageNameIsRequired()
        {
            // Wait for error message to appear
            Thread.Sleep(500); // Replace with explicit wait in production

            // Check for common error messages for empty language name
            var possibleMessages = new[] {
                "Please enter language",
                "Language name is required",
                "Language is required",
                "required"
            };

            var isErrorDisplayed = possibleMessages.Any(msg =>
                _languagePage.IsErrorMessageDisplayed(msg));

            Assert.That(isErrorDisplayed,
                "Expected error message for empty language name was not displayed");
        }
        #endregion
    }
}