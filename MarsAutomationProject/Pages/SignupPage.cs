using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarsAutomationProject.Pages
{
    public class SignupPage
    {
        private IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public SignupPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        }
        public void NavigateToSignup(string url)
        {
            try
            {
                _driver.Navigate().GoToUrl(url);
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to navigate to login page.", ex);
            }
        }
        public void SignUp(string firstName, string lastName, string email, string password, string confirmPassword)
        {
            try
            {
                // Wait for the active modal to appear
                var activeModal = _wait.Until(d =>
                    d.FindElement(By.CssSelector("div.ui.modal.transition.visible.active")));

                // Locate all the input fields
                var firstNameInput = activeModal.FindElement(By.Name("firstName"));
                var lastNameInput = activeModal.FindElement(By.Name("lastName"));
                var emailInput = activeModal.FindElement(By.Name("email"));
                var passwordInput = activeModal.FindElement(By.Name("password"));
                var confirmPasswordInput = activeModal.FindElement(By.Name("confirmPassword"));
                var terms = _wait.Until(d => d.FindElement(By.Name("terms")));


                // Fill the form
                firstNameInput.Clear();
                firstNameInput.SendKeys(firstName);

                lastNameInput.Clear();
                lastNameInput.SendKeys(lastName);

                emailInput.Clear();
                emailInput.SendKeys(email);

                passwordInput.Clear();
                passwordInput.SendKeys(password);

                confirmPasswordInput.Clear();
                confirmPasswordInput.SendKeys(confirmPassword); // Now accepts separate input

                if (!terms.Selected)
                    terms.Click();

                // Click the Join button (which is a <div> with an ID)
                var joinButton = activeModal.FindElement(By.Id("submit-btn"));
                joinButton.Click();
            }
            catch (NoSuchElementException ex)
            {
                throw new Exception("Sign-up form element not found.", ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error during sign-up.", ex);
            }
        }
        public void ClickJoin()
        {
            try
            {
                // Locate the Join button (not a link)
                var join = _wait.Until(d => d.FindElement(By.XPath("//button[text()='Join']")));
                join.Click();

                // Wait until email input is visible (assuming sign-up form appears)
                _wait.Until(d => d.FindElement(By.Name("email")).Displayed);
            }
            catch (NoSuchElementException ex)
            {
                throw new Exception("Join button not found.", ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error clicking Join button.", ex);
            }
        }
        public void ClickSignup()
        {


            try
            {
                var signIn = _wait.Until(d => d.FindElement(By.LinkText("Sign In")));
                signIn.Click();
                _wait.Until(d => d.FindElement(By.Name("email")).Displayed);
            }
            catch (NoSuchElementException ex)
            {
                throw new Exception("Sign In link not found.", ex);
            }
            catch (Exception ex)
            {
                throw new Exception("Error clicking Sign In link.", ex);
            }


        }
        public bool IsConfirmationDisplayed()
        {
            try
            {
                var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(5)); // short wait
                var element = wait.Until(driver =>
                {
                    var elements = driver.FindElements(By.CssSelector("div.ns-box-inner"));
                    return elements.FirstOrDefault(); // returns null until at least one is found
                });

                if (element == null)
                    return false;

                string data = element.Text.Trim();
                if (data != null)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (WebDriverTimeoutException)
            {
                Console.WriteLine("Toast did not appear in time.");
                return false;
            }
            catch (StaleElementReferenceException)
            {
                Console.WriteLine("Toast disappeared before reading text.");
                return false;
            }
        }
        public bool IsSignupButtonEnabled()
        {
            // Wait for the active modal to appear
            var activeModal = _wait.Until(d =>
                d.FindElement(By.CssSelector("div.ui.modal.transition.visible.active")));


            // Click the Join button (which is a <div> with an ID)
            var joinButton = activeModal.FindElement(By.Id("submit-btn"));


            return joinButton.Enabled; // Will return false if disabled
        }
    }
}
