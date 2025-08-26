using Microsoft.Playwright.MSTest;

namespace PlaywrightTests;

[TestClass]
public class ExampleTest: PageTest
{
    [TestMethod]
    public async Task TestMethod1()
    {
        await Page.GotoAsync("https://www.saucedemo.com/");
        await Page.FillAsync("#user-name", TestEnvironmentVariables.Username);
        await Page.FillAsync("#password", TestEnvironmentVariables.Password);

        await Page.ClickAsync("#login-button");

        var items = Page.Locator("[data-test=\"inventory-item\"]");
        var itemCount = await items.CountAsync();

        for (int i = 0; i < itemCount; i++)
        {
            var currentItem = items.Nth(i);
            var inventoryName = await currentItem.Locator("[data-test=\"inventory-item-name\"]").InnerTextAsync();

            if (inventoryName.Contains("T-Shirt"))
            {
                await currentItem.Locator("button").ClickAsync();
                   
                break;
            }
        }

        await Page.ClickAsync("[data-test=\"shopping-cart-link\"]");
        await Page.ClickAsync("#checkout");        

        await Page.Locator("[data-test=\"firstName\"]").FillAsync("John");    
        await Page.Locator("[data-test=\"lastName\"]").FillAsync("Doe");
        await Page.Locator("[data-test=\"postalCode\"]").FillAsync("LV-1000");

        await Page.ClickAsync("#continue");
        await Page.ClickAsync("#finish");

     
        var purchaseResults = Page.Locator("[data-test=\"complete-header\"]");
        // Expect the text to contain the substring
        await Expect(purchaseResults).ToContainTextAsync("Thank you for your order!");
    }
}