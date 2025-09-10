using Microsoft.Playwright;
using System;
using System.Threading.Tasks;

namespace PlaywrightTests.Pages
{
    public class AssetCreatePage
    {
        private readonly IPage _page;
        public AssetCreatePage(IPage page) => _page = page;

        private ILocator CreateNewLink => _page.Locator("text=Create New");
        private ILocator AssetTag => _page.Locator("#asset_tag");
        private ILocator ModelContainer => _page.Locator("#select2-model_select_id-container");
        private ILocator StatusContainer => _page.Locator("#select2-status_select_id-container");
        private ILocator AssignedUserContainer => _page.Locator("#select2-assigned_user_select-container");
        private ILocator SubmitButton => _page.Locator("#submit_button");

        public async Task OpenCreateFormAsync()
        {
            await CreateNewLink.ClickAsync();
            await _page.ClickAsync("a[href='https://demo.snipeitapp.com/hardware/create']");
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        public async Task CreateMacbookPro13Async(string assetTag)
        {
            await AssetTag.FillAsync(assetTag);

            // select model (select2)
            await ModelContainer.ClickAsync();
            await _page.FillAsync(".select2-search__field", "Macbook Pro 13");
            await _page.ClickAsync("li.select2-results__option:has-text(\"Macbook Pro 13\")");

            // select status
            await StatusContainer.ClickAsync();
            await _page.FillAsync(".select2-search__field", "Ready to Deploy");
            await _page.ClickAsync("li.select2-results__option:has-text(\"Ready to Deploy\")");

            // assign random user (pick first)
            await AssignedUserContainer.ClickAsync();
            await _page.FillAsync(".select2-search__field", "");
            await _page.ClickAsync("li.select2-results__option");

            await SubmitButton.ClickAsync();
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }
    }
}
