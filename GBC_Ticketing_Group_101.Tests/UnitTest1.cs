using GBC_Ticketing_Group_101.Models;
using Xunit;

namespace GBC_Ticketing_Group_101.Tests
{
    public class UnitTest1
    {
        [Fact]
        public void Event_Model_ShouldInstantiate()
        {
            var evt = new Event();
            Assert.NotNull(evt);
            Assert.IsType<Event>(evt);
        }

        [Fact]
        public void Purchase_Default_TotalCost_ShouldBeZero()
        {
            var purchase = new Purchase();
            Assert.Equal(0, purchase.TotalCost);
        }

        [Fact]
        public void Event_TicketPrice_ShouldBe_NonNegative()
        {
            var evt = new Event { TicketPrice = 10m };
            Assert.True(evt.TicketPrice >= 0);
        }

        [Fact]
        public void Event_Rating_Should_Update_Correctly()
        {
            var evt = new Event { AverageRating = 4.0, RatingCount = 2 };
            var total = evt.AverageRating * evt.RatingCount + 5; // old total 8 + 5
            evt.RatingCount += 1;
            evt.AverageRating = total / evt.RatingCount;

            Assert.Equal(3, evt.RatingCount);
            Assert.Equal(4.333, evt.AverageRating, 3);
        }

        [Fact]
        public void Event_AvailableTickets_Should_Decrease_OnPurchase()
        {
            var evt = new Event { AvailableTickets = 100 };
            var purchaseEvent = new PurchaseEvent { Event = evt, Quantity = 3 };

            evt.AvailableTickets -= purchaseEvent.Quantity;

            Assert.Equal(97, evt.AvailableTickets);
        }
    }
}