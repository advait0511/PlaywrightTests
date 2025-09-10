using Microsoft.Playwright.NUnit;
using Microsoft.Playwright;
using NUnit.Framework;
using System;
using System.Threading.Tasks;
using PlaywrightTests.Pages;

namespace PlaywrightTests.Tests
{
    [Parallelizable(ParallelScope.Self)]
    public class AssetTests : PageTest
    {
        [Test]
        public async Task CreateAndVerifyAsset()
        {
            var login = new LoginPage(Page);
            await login.NavigateAsync();
            await login.LoginAsync();
            Console.WriteLine("Logged in successfully.");

            var create = new AssetCreatePage(Page);
            await create.OpenCreateFormAsync();
            Console.WriteLine("Opened asset creation form.");

            var assetTag = "Asset-" + Guid.NewGuid().ToString("N").Substring(0, 10);
            await create.CreateMacbookPro13Async(assetTag);
            Console.WriteLine($"Asset created with unique tag: {assetTag}");

            // search
            var searchBox = Page.GetByRole(AriaRole.Searchbox, new() { Name = "Search" });
            await searchBox.ClickAsync();
            await searchBox.FillAsync(assetTag);
            Console.WriteLine("Search completed for asset tag.");

            // click the resulting asset link
            await Page.GetByRole(AriaRole.Link, new() { Name = assetTag }).ClickAsync();
            Console.WriteLine("Navigated to asset details page.");

            // validate details
            var details = new AssetDetailsPage(Page);
            await details.AssertAssetDetailsAsync(assetTag, "Macbook Pro 13", "Ready to Deploy");
            Console.WriteLine("Asset details validated successfully.");

            await details.AssertHistoryContainsAsync(assetTag, "Macbook Pro 13");
            Console.WriteLine("Asset history validated successfully.");
        }
    }
}
