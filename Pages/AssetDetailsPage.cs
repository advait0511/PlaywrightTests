using Microsoft.Playwright;
using System.Threading.Tasks;
using static Microsoft.Playwright.Assertions;

namespace PlaywrightTests.Pages
{
    public class AssetDetailsPage
    {
        private readonly IPage _page;
        public AssetDetailsPage(IPage page) => _page = page;

        // keep selectors same as your working script (XPath used there)
        public ILocator AssetTagLocator => _page.Locator("xpath=//*[@id=\"details\"]/div/div/div[2]/div/div[1]/div[2]/span");
        public ILocator ModelLocator => _page.Locator("xpath=//*[@id=\"details\"]/div/div/div[2]/div/div[6]/div[2]/a");
        public ILocator StatusLocator => _page.Locator("xpath=//*[@id=\"details\"]/div/div/div[2]/div/div[2]/div[2]");

        public async Task AssertAssetDetailsAsync(string expectedTag, string expectedModel, string expectedStatus)
        {
            await Expect(AssetTagLocator).ToContainTextAsync(expectedTag);
            await Expect(ModelLocator).ToContainTextAsync(expectedModel);
            await Expect(StatusLocator).ToContainTextAsync(expectedStatus);
        }

        public async Task AssertHistoryContainsAsync(string expectedTag, string expectedModel)
        {
            // go to History tab
            await _page.GetByRole(AriaRole.Link, new() { Name = "History" }).ClickAsync();
            // Wait for history row and assert
            var historyLocator = _page.Locator("xpath=//*[@id=\"assetHistory\"]/tbody/tr[1]/td[5]/nobr/a");
            await Expect(historyLocator).ToContainTextAsync(expectedTag);
            await Expect(historyLocator).ToContainTextAsync(expectedModel);
        }
    }
}
