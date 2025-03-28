using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TedSolutionBLL;
namespace TestNinja.UnitTests
{
    [TestClass]
    public class ReservationTests
    {
        [TestMethod]
        //format for Unit Test
        //CanBeCancelledBy_Scenario_ExpectedBehavior

        //there's 3 part
        // the 1st part is the name if the method
        // the 2nd part is the scenario we're testing
        // the 3rd part is the expected behavior

        //parameters Method/Function Name, Scenario, Expected behavior
        public void CanBeCancelledBy_AdminCancelling_ReturnsTrue()
        {
            //the triple A

            //Arrange

            //Act

            //Assert


            var reservation = new Reservation();

            var result = reservation.CanBeCancelledBy(new TedSolutionBLL.Reservation.User { IsAdmin = true });

            Assert.IsTrue(result);
        }

         [TestMethod]
        //parameters Method/Function Name, Scenario, Expected behavior
        public void CanBeCancelledBy_SameUserCancellingTheReservation_ReturnsTrue()
        {
            //the triple A

            //Arrange
            var user = new TedSolutionBLL.Reservation.User();
            var reservation = new Reservation { MadeBy = user };

            //Act
            var result = reservation.CanBeCancelledBy(user);


            //var result = reservation.CanBeCancelledBy(new TedSolutionBLL.Reservation.User { IsAdmin = true });

            //Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void CanBeCancelledBy_AnotherUserCancellingReservation_ReturnsFalse()
        {
            //the triple A

            //Arrange
            var reservation = new Reservation { MadeBy = new Reservation.User() };//();

            //Act
            //var result = reservation.MadeBy.IsAdmin = true;
            var result = reservation.CanBeCancelledBy(new Reservation.User());

            //Assert
            Assert.IsFalse(result);
        }
    }
}
