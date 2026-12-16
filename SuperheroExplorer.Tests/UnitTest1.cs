
using Microsoft.Playwright;
using Xunit;

namespace SuperheroExplorer.Tests;

public class HomePageTests
{
    [Fact]
    public async Task HomePage_Loads_AndSearchesForBatman()
    {
        using var playwright = await Playwright.CreateAsync();

        await using var browser = await playwright.Chromium.LaunchAsync(
            new BrowserTypeLaunchOptions
            {
                Headless = true
            });

        var page = await browser.NewPageAsync();

        // Open the application
        await page.GotoAsync("http://localhost:5000");

        // Check the homepage heading
        await page.GetByRole(AriaRole.Heading,
            new() { Name = "Superhero Universe Explorer" })
            .WaitForAsync();

        // Find the search box and search for Batman
        var searchBox = page.GetByPlaceholder(
            "Search Batman, Spider-Man...");

        await searchBox.WaitForAsync();
        await searchBox.FillAsync("Batman");

        // Wait for the search results
        var characterCards = page.Locator(".card-title");

        await characterCards.First.WaitForAsync();

        // Retrieve character names
        var names = await characterCards.AllTextContentsAsync();

        // Check that results were returned
        Assert.NotEmpty(names);

        // Check that every result matches Batman
        Assert.All(names, name =>
            Assert.Contains("Batman", name,
                StringComparison.OrdinalIgnoreCase));
    }
    [Fact]
    public async Task PublisherFilter_ShowsOnlyMarvelCharacters()
    {
        using var playwright = await Playwright.CreateAsync();

        await using var browser = await playwright.Chromium.LaunchAsync(
            new BrowserTypeLaunchOptions
            {
                Headless = true
            });

        var page = await browser.NewPageAsync();

        // Open the application
        await page.GotoAsync("http://localhost:5000");

        // Wait for the publisher filter
        var publisherFilter = page.Locator("#publisherFilter");
        await publisherFilter.WaitForAsync();

        // Select Marvel Comics
        await publisherFilter.SelectOptionAsync("Marvel Comics");

        // Get all displayed superhero cards
        var characterCards = page.Locator(".card");

        await characterCards.First.WaitForAsync();

        var cardCount = await characterCards.CountAsync();

        // Check that Marvel characters were returned
        Assert.True(cardCount > 0);

        // Check that every displayed character belongs to Marvel Comics
        var cardTexts = await characterCards.AllTextContentsAsync();

        Assert.All(cardTexts, text =>
            Assert.Contains("Marvel Comics", text,
                StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Sorting_DisplaysCharactersInDescendingAlphabeticalOrder()
    {
        using var playwright = await Playwright.CreateAsync();

        await using var browser = await playwright.Chromium.LaunchAsync(
            new BrowserTypeLaunchOptions
            {
                Headless = true
            });

        var page = await browser.NewPageAsync();

        await page.GotoAsync("http://localhost:5000");

        var characterCards = page.Locator(".card-title");
        await characterCards.First.WaitForAsync();

        await page.Locator("#sortCharacters")
            .SelectOptionAsync("NameDescending");

        var names = await characterCards.AllTextContentsAsync();

        var expectedNames = names
            .OrderByDescending(name => name)
            .ToList();

        Assert.Equal(expectedNames, names);
    }

}
