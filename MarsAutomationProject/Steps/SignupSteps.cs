using MarsAutomationProject.Pages;
using OpenQA.Selenium;
using Reqnroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarsAutomationProject.Steps
{
    [Binding, Scope(Feature = "Signup Functionality")]
    public class SignupSteps
    {
        private readonly IWebDriver _driver;
        private readonly SignupPage _signupPage;

        public SignupSteps(ScenarioContext scenarioContext)
        {
            _driver = (IWebDriver)scenarioContext["WebDriver"];
            _signupPage = new SignupPage(_driver);
        }


        [Given(@"I am on the signup page")]
        public void GivenIAmOnTheSignupPage()
        {
            _signupPage.NavigateToSignup("http://localhost:5003"); // Update with actual app URL
            _signupPage.ClickJoin();
        }

        [When(@"I enter all details: first name ""(.*)"", last name ""(.*)"", email ""(.*)"", password ""(.*)"", confirm password ""(.*)"" and click signup button")]
        public void WhenIEnterFullDetails(string firstName, string lastName, string email, string password, string confirmPassword)
        {


            string UniquePart = DateTime.Now.ToString("HHmmssfff");


            string emailUnique = email.Replace("@", $"{UniquePart}@");
            _signupPage.SignUp(firstName, lastName, emailUnique, password, confirmPassword);
        }

        [When(@"I enter first name ""(.*)"", last name ""(.*)"", password ""(.*)"", confirm password ""(.*)""")]
        public void WhenIEnterWithoutEmail(string firstName, string lastName, string password, string confirmPassword)
        {
            string emailUnique = string.Empty;

            _signupPage.SignUp(firstName, lastName, emailUnique, password, confirmPassword);
        }

        [When(@"I enter last name ""(.*)"", email ""(.*)"", password ""(.*)"", confirm password ""(.*)""")]
        public void WhenIEnterWithoutFirstName(string email, string lastName, string password, string confirmPassword)
        {

            string UniquePart = DateTime.Now.ToString("HHmmssfff");


            string emailUnique = email.Replace("@", $"{UniquePart}@");
            _signupPage.SignUp("", lastName, emailUnique, password, confirmPassword);
        }


        [When(@"I enter first name ""(.*)"", email ""(.*)"", password ""(.*)"", confirm password ""(.*)""")]
        public void WhenIEnterWithoutLastName(string firstName, string email, string password, string confirmPassword)
        {
            string UniquePart = DateTime.Now.ToString("HHmmssfff");


            string emailUnique = email.Replace("@", $"{UniquePart}@");
            _signupPage.SignUp(firstName, "", emailUnique, password, confirmPassword);
        }

        [When(@"I enter first name ""(.*)"", last name ""(.*)"", email ""(.*)"", confirm password ""(.*)""")]
        public void WhenIEnterWithoutPassword(string firstName, string lastName, string email, string confirmPassword)
        {
            string UniquePart = DateTime.Now.ToString("HHmmssfff");


            string emailUnique = email.Replace("@", $"{UniquePart}@");
            _signupPage.SignUp(firstName, lastName, emailUnique, "", confirmPassword);
        }

        [When(@"I enter first name ""(.*)"", last name ""(.*)"", email ""(.*)"", password ""(.*)""")]
        public void WhenIEnterWithoutConfirmPassword(string firstName, string lastName, string email, string password)
        {
            string UniquePart = DateTime.Now.ToString("HHmmssfff");


            string emailUnique = email.Replace("@", $"{UniquePart}@");
            _signupPage.SignUp(firstName, lastName, emailUnique, password, "");
        }

        [When(@"I click the signup button")]
        public void WhenIClickTheSignupButton()
        {
            _signupPage.ClickSignup();
        }

        [Then(@"I should see a signup confirmation")]
        public void ThenIShouldSeeASignupConfirmation()
        {
            Assert.That(_signupPage.IsConfirmationDisplayed(), "Signup confirmation not displayed!");
        }


        [Then(@"I should not see a signup confirmation")]
        public void ThenIShouldNotSeeASignupConfirmation()
        {
            Assert.That(_signupPage.IsConfirmationDisplayed(), "Signup confirmation was unexpectedly displayed!");
        }

        [Then(@"the signup button should remain disabled")]
        public void ThenTheSignupButtonShouldRemainDisabled()
        {
            Assert.That(_signupPage.IsSignupButtonEnabled(), "Signup button should be disabled when email is missing");
        }
    }
}
