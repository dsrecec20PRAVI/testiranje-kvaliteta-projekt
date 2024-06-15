using BusinessLayer.Exceptions;
using BusinessLayer.Services;
using DataLayer;
using DataLayer.Exceptions;
using MacrosManagerIntegrationTests.DatabaseManagers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace MacrosManagerIntegrationTests.IntegrationTests
{
    public class GoalExpectationServiceTests
    {
        public GoalExpectationServiceTests()
        {
            GoalExpectationServiceDatabaseManager.Instance.Clear();
            GoalExpectationServiceDatabaseManager.Instance.AddMockData();
        }

        private GoalExpectationService InitializeGoalExpectationService()
        {
            var goalExpectationService = new GoalExpectationService();
            return goalExpectationService;
        }

        [Fact]
        public void GetAll_WhenCalled_ReturnsGoalExpectations()
        {
            // Arrange
            var goalExpectationService = InitializeGoalExpectationService();

            // Act
            var goalExpectations = goalExpectationService.GetAll();

            // Assert
            Assert.Multiple(() =>
            {
                Assert.NotNull(goalExpectations);
                Assert.NotEmpty(goalExpectations);
            });
        }

        [Fact]
        public void GetGoalExpectation_GivenGoalExpectationExists_ReturnsGoalExpectation()
        {
            // Arrange
            var goalExpectationService = InitializeGoalExpectationService();
            var goalExpectationId = 4;

            // Act
            var goalExpectation = goalExpectationService.GetGoalExpectation(goalExpectationId);

            // Assert
            Assert.NotNull(goalExpectation);
        }

        [Fact]
        public void Add_GivenGoalExpectationNotExists_AddsGoalExpectation()
        {
            // Arrange
            var goalExpectationService = InitializeGoalExpectationService();
            var goalExpectation = new GoalExpectation
            {
                id = 5,
                name = "Testic",
                description = "Testic"
            };

            // Act
            goalExpectationService.Add(goalExpectation);
            var gottenGoalExpectation = goalExpectationService.GetGoalExpectation(goalExpectation.id);
            
            // Assert
            Assert.NotNull(gottenGoalExpectation);
        }

        [Fact]
        public void Update_GivenGoalExpectationExists_UpdatesGoalExpectation()
        {
            // Arrange
            var goalExpectationService = InitializeGoalExpectationService();
            var goalExpectation = new GoalExpectation
            {
                id = 4,
                name = "Testic",
                description = "Testic"
            };

            // Act
            goalExpectationService.Update(goalExpectation);
            var gottenGoalExpectation = goalExpectationService.GetGoalExpectation(goalExpectation.id);

            // Assert
            Assert.NotNull(gottenGoalExpectation);
        }

        [Fact]
        public void Delete_GivenGoalExpectationExists_DeletesGoalExpectation()
        {
            // Arrange
            var goalExpectationService = InitializeGoalExpectationService();
            var goalExpectationId = 4;

            // Act
            goalExpectationService.Delete(goalExpectationId);
            var gottenGoalExpectation = goalExpectationService.GetGoalExpectation(goalExpectationId);

            // Assert
            Assert.Null(gottenGoalExpectation);
        }

    }
}
