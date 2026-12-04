using Core.Reporting;
using Domain.Models.RestfulBooker;
using Domain.TestData.RestfulBooker;
using Tests.Fixtures;
using Tests.Infrastructure;

namespace Tests.Api;

[ReportSuite("API", "Restful Booker", "Booking journeys")]
[ReportTags("api", "restful-booker", "regression")]
[Trait("Category", "regression")]
public class BookingApiJourneyTests(ApiFixture fixture) : ApiTestBase(fixture)
{
    [Theory]
    [InlineData("firstname")]
    [InlineData("lastname")]
    [InlineData("both")]
    public Task BookingSearch_Should_ReturnOnlyMatchingBookings(string filter) => RunAsync(async () =>
    {
        var booking = UniqueGuest();
        var match = await CreateBookingAsync(booking);
        var sameFirstName = await CreateBookingAsync(booking with { LastName = BookingMother.Standard().LastName });
        var sameLastName = await CreateBookingAsync(booking with { FirstName = "Other guest" });
        var firstNameQuery = $"firstname={Uri.EscapeDataString(booking.FirstName)}";
        var lastNameQuery = $"lastname={Uri.EscapeDataString(booking.LastName)}";

        var (query, expected) = filter switch
        {
            "firstname" => (firstNameQuery, new[] { match.BookingId, sameFirstName.BookingId }),
            "lastname" => (lastNameQuery, new[] { match.BookingId, sameLastName.BookingId }),
            "both" => ($"{firstNameQuery}&{lastNameQuery}", new[] { match.BookingId }),
            _ => throw new ArgumentOutOfRangeException(nameof(filter), filter, "Unknown booking filter.")
        };

        var results = await SearchAsync(query);
        Report.Step("Verify the filter returns exactly the matching booking IDs", () =>
            Assert.Equal(expected.Order(), results.Select(result => result.Id).Order()));
    });

    [Fact]
    public Task BookingSearch_Should_ReturnEmptyForUnknownGuest() => RunAsync(async () =>
    {
        var booking = UniqueGuest();
        var results = await SearchAsync($"lastname={Uri.EscapeDataString(booking.LastName)}");

        Report.Step("Verify the unknown guest has no bookings", () => Assert.Empty(results));
    });

    [Fact]
    public Task BookingSearch_Should_ReflectGuestRename() => RunAsync(async () =>
    {
        var booking = UniqueGuest();
        var created = await CreateBookingAsync(booking);
        var originalQuery = $"lastname={Uri.EscapeDataString(booking.LastName)}";
        var originalResults = await SearchAsync(originalQuery);
        Report.Step("Verify the original guest can find the booking", () =>
            Assert.Equal(created.BookingId, Assert.Single(originalResults).Id));

        var newLastName = BookingMother.Standard().LastName;
        var auth = await GetAuthHeadersAsync();
        var updated = await Client.PatchAsync<Booking>(
            $"booking/{created.BookingId}", new BookingPatch { LastName = newLastName }, auth);
        Report.Step("Verify the updated guest name", () =>
            Assert.Equal(booking with { LastName = newLastName }, updated));

        var oldResults = await SearchAsync(originalQuery);
        var newResults = await SearchAsync($"lastname={Uri.EscapeDataString(newLastName)}");
        Report.Step("Verify the booking is indexed under the updated guest", () =>
        {
            Assert.Empty(oldResults);
            Assert.Equal(created.BookingId, Assert.Single(newResults).Id);
        });
    });

    [Theory]
    [InlineData("price")]
    [InlineData("deposit")]
    public Task Patch_Should_PersistExplicitDefaultValue(string field) => RunAsync(async () =>
    {
        var booking = BookingMother.Standard();
        var created = await CreateBookingAsync(booking);
        var auth = await GetAuthHeadersAsync();
        var endpoint = $"booking/{created.BookingId}";
        var (patch, expected) = field == "price"
            ? (new BookingPatch { TotalPrice = 0 }, booking with { TotalPrice = 0 })
            : (new BookingPatch { DepositPaid = false }, booking with { DepositPaid = false });

        var updated = await Client.PatchAsync<Booking>(endpoint, patch, auth);
        var persisted = await Client.GetAsync<Booking>(endpoint);

        Report.Step("Verify the explicit field value in the update and stored booking", () =>
        {
            Assert.Equal(expected, updated);
            Assert.Equal(expected, persisted);
        });
    });

    [Fact]
    public Task Delete_Should_RemoveBookingFromGuestSearch() => RunAsync(async () =>
    {
        var booking = UniqueGuest();
        var created = await CreateBookingAsync(booking);
        var query = $"lastname={Uri.EscapeDataString(booking.LastName)}";
        var beforeDelete = await SearchAsync(query);
        Report.Step("Verify the booking appears in the guest search", () =>
            Assert.Equal(created.BookingId, Assert.Single(beforeDelete).Id));

        var auth = await GetAuthHeadersAsync();
        var status = await Client.DeleteAsync($"booking/{created.BookingId}", auth);
        var afterDelete = await SearchAsync(query);
        Report.Step("Verify deletion removes the booking from the guest search", () =>
        {
            Assert.Equal(201, status);
            Assert.Empty(afterDelete);
        });
    });

    [Theory]
    [InlineData("")]
    [InlineData("Late check-in & breakfast")]
    public Task Create_Should_RoundTripAdditionalNeeds(string additionalNeeds) => RunAsync(async () =>
    {
        var booking = new BookingBuilder().WithAdditionalNeeds(additionalNeeds).Build();
        var created = await CreateBookingAsync(booking);
        var persisted = await Client.GetAsync<Booking>($"booking/{created.BookingId}");

        Report.Step("Verify additional needs in the creation response and stored booking", () =>
        {
            Assert.Equal(booking, created.Booking);
            Assert.Equal(booking, persisted);
        });
    });

    private static Booking UniqueGuest() =>
        new BookingBuilder().WithName($"Guest {Guid.NewGuid():N}", $"Family-{Guid.NewGuid():N}").Build();

    private async Task<List<BookingId>> SearchAsync(string query) =>
        Assert.IsType<List<BookingId>>(await Client.GetAsync<List<BookingId>>($"booking?{query}"));
}
