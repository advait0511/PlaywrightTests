using Microsoft.Playwright;
using System.Threading.Tasks;

namespace PlaywrightTests.Pages
{
    public class LoginPage
    {
        private readonly IPage _page;
        public LoginPage(IPage page) => _page = page;

        private ILocator Username => _page.Locator("#username");
        private ILocator Password => _page.Locator("#password");
        private ILocator Submit => _page.Locator("button[type='submit']");

        public async Task NavigateAsync()
        {
            await _page.GotoAsync("https://demo.snipeitapp.com/login", new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
        }

        public async Task LoginAsync(string username = "admin", string password = "password")
        {
            await Username.FillAsync(username);
            await Password.FillAsync(password);
            await Submit.ClickAsync();
            // rely on Playwright auto-wait; wait for a known element in the landing/dashboard
            await _page.Locator("text=Create New").WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
        }
    }
}
