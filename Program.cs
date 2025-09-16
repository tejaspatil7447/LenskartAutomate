using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.DevTools.V129.FedCm;
using OpenQA.Selenium.Interactions;

// using LenskartAutomation.Pages;
using System.Threading;
public class Program
{
    public static void Main(string[] args)
    {
        OpenQA.Selenium.WebDriver driver = new ChromeDriver();
        driver.Manage().Window.Maximize();
        driver.Navigate().GoToUrl("https://www.lenskart.com/");
        System.Threading.Thread.Sleep(TimeSpan.FromSeconds(3));
        
        Login("8696203520",driver);     
    }

    public static void Login(string username, OpenQA.Selenium.WebDriver driver)
    {
        By loginButton = By.XPath("//*[@id='header']/div[2]/div/div[2]/button[2]/span[2]");
        By inputBox = By.Name("emailOrPhone");
        By closepopup = By.Id("wzrk-cancel");
        By signin = By.XPath("/html/body/div[3]/div[2]/div[3]/div/div/div/div[2]/div[9]/div/button");
        //Sections
        // By eyeglasses = By.Id("lrd1");
        IWebElement eyeglasses = driver.FindElement(By.Id("lrd1"));
        IWebElement egMen = driver.FindElement(By.XPath("/html/body/div[3]/div[2]/div[1]/header/div/div[3]/nav/div[1]/div[1]/div/div/div[3]/div[1]/span"));
        IWebElement egWomen = driver.FindElement(By.XPath("//*[@id='header']/div[3]/nav/div[1]/div[1]/div/div/div[3]/div[2]/span"));
        IWebElement egKids = driver.FindElement(By.XPath("//*[@id='header]/div[3]/nav/div[1]/div[1]/div/div/div[3]/div[3]/span"));
        IWebElement egClassic = driver.FindElement(By.XPath("/html/body/div[3]/div[2]/div[1]/header/div/div[3]/nav/div[1]/div[1]/div/div/div[5]/a[1]/div[1]/span[1]"));
        IWebElement egPremium = driver.FindElement(By.XPath("/html/body/div[3]/div[2]/div[1]/header/div/div[3]/nav/div[1]/div[1]/div/div/div[5]/a[2]/div[1]/span[1]"));
        IWebElement egBudget = driver.FindElement(By.XPath("/html/body/div[3]/div[2]/div[1]/header/div/div[3]/nav/div[1]/div[1]/div/div/div[5]/a[3]/div[1]/span[1]"));


        By screenglasses = By.Id("lrd2");

        By lenses = By.Id("lrd4");
        By sunglasses = By.Id("lrd5");
        By storeLocator = By.Id("lrd9");




        driver.FindElement(closepopup).Click();

        driver.FindElement(loginButton).Click();
        System.Threading.Thread.Sleep(TimeSpan.FromSeconds(1));
        driver.FindElement(signin).Click();
        System.Threading.Thread.Sleep(TimeSpan.FromSeconds(1));

        driver.FindElement(inputBox).SendKeys(username);
        System.Threading.Thread.Sleep(TimeSpan.FromSeconds(20));

        Actions action = new Actions(driver);
        action.MoveToElement(eyeglasses).Perform();
        System.Threading.Thread.Sleep(TimeSpan.FromSeconds(1));
        action.MoveToElement(egMen).Perform();
        System.Threading.Thread.Sleep(TimeSpan.FromSeconds(1));
        action.MoveToElement(egPremium).Click();
        System.Threading.Thread.Sleep(TimeSpan.FromSeconds(10));


        driver.Quit();
    }
}

    //     LoginPage loginPage = new LoginPage(driver);
    //     loginPage.Login("7038201828");

    //     System.Threading.Thread.Sleep(5000); // See it happen
    //     driver.Quit();
    //     Thread.Sleep(15000);

    //     driver.Quit();
    // }
