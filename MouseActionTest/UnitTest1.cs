using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;

namespace MouseActionTest
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void Test1()
        {
            IWebDriver driver = new ChromeDriver();
            /*
            driver.Navigate().GoToUrl("https://selenium08.blogspot.com/2020/01/click-and-hold.html");

            IWebElement boxA = driver.FindElement(By.XPath("//li[@name='A']"));
            IWebElement boxD = driver.FindElement(By.XPath("//li[@name='D']"));
            IWebElement boxE = driver.FindElement(By.XPath("//li[@name='E']"));

            Actions action = new Actions(driver);
            
            //action.MoveToElement(boxA);
            //action.ClickAndHold();
            //action.MoveToElement(boxD);
            //action.Release()
            

            action.ContextClick(boxE)

            action.DoubleClick(boxD).Perform();
            */
            driver.Navigate().GoToUrl("https://selenium08.blogspot.com/2020/01/drag-drop.html");

            IWebElement element1 = driver.FindElement(By.Id("draggable"));
            IWebElement element2 = driver.FindElement(By.Id("droppable"));
            Actions action = new Actions(driver);
            action.DragAndDrop(element1, element2)
                .Perform();
        }


        
    }
}