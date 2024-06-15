using BusinessLayer.Exceptions;
using BusinessLayer.Services;
using DataLayer;
using DataLayer.Exceptions;
using DataLayer.Repositories;
using FakeItEasy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace MacrosManagerTests.UnitTests.Services
{
    public class GoalExpectationServiceTests
    {
        [Fact]
        public void GoalExpectationService_WhenGoalExpectationServiceIsCreated_CreatesGoalExpectationService()
        {
            // Arrange
            var goalExpectationService = new GoalExpectationService();
            // Act
            // Assert
            Assert.NotNull(goalExpectationService);
        }

        [Fact]
        public void GetAll_WhenCalled_ReturnsAllGoalExpectations()
        {
            // Arrange
            var repo = A.Fake<IGoalExpectationRepository>();
            var goalExpectationService = new GoalExpectationService(repo);
            var goalExpectations = new List<GoalExpectation>
            {
                new GoalExpectation { id = 1, name = "Goal 1" },
                new GoalExpectation { id = 2, name = "Goal 2" }
            };
            A.CallTo(() => repo.GetAll()).Returns(goalExpectations);

            // Act
            var result = goalExpectationService.GetAll();

            // Assert
            Assert.Equal(goalExpectations, result);
        }
        [Fact]
        public void GetAll_GivenErrorInRetrievingGoalExpectations_ThrowsGoalExpectationServiceRetrieveException()
        {
            // Arrange
            var repo = A.Fake<IGoalExpectationRepository>();
            var goalExpectationService = new GoalExpectationService(repo);
            A.CallTo(() => repo.GetAll()).Throws(new GoalExpectationException("Error retrieving goal expectations."));

            // Act
            var ex = Assert.Throws<GoalExpectationServiceRetrieveException>(() => goalExpectationService.GetAll());

            // Assert
            Assert.Equal("Error retrieving goal expectations.", ex.Message);
        }
        [Fact]
        public void GetAll_GivenUnexpectedErrorInRetrievingGoalExpectations_ThrowsGoalExpectationServiceException()
        {
            // Arrange
            var repo = A.Fake<IGoalExpectationRepository>();
            var goalExpectationService = new GoalExpectationService(repo);
            A.CallTo(() => repo.GetAll()).Throws(new Exception("An unexpected error occurred."));

            // Act
            var ex = Assert.Throws<GoalExpectationServiceException>(() => goalExpectationService.GetAll());

            // Assert
            Assert.Equal("An unexpected error occurred in GoalExpectationService.", ex.Message);
        }
        [Fact]
        public void Add_GivenNewGoalExpectation_AddsNewGoalExpectation()
        {
            // Arrange
            var repo = A.Fake<IGoalExpectationRepository>();
            var goalExpectationService = new GoalExpectationService(repo);
            var newGoalExpectation = new GoalExpectation { id = 1, name = "Goal 1" };

            // Act
            goalExpectationService.Add(newGoalExpectation);

            // Assert
            A.CallTo(() => repo.Add(newGoalExpectation)).MustHaveHappened();
        }
        [Fact]
        public void Add_GivenErrorInAddingGoalExpectation_ThrowsGoalExpectationServiceInsertException()
        {
            // Arrange
            var repo = A.Fake<IGoalExpectationRepository>();
            var goalExpectationService = new GoalExpectationService(repo);
            var newGoalExpectation = new GoalExpectation { id = 1, name = "Goal 1" };
            var exGoal = new Exception();
            A.CallTo(() => repo.Add(newGoalExpectation)).Throws(new GoalExpectationInsertException("Error adding goal expectation.", exGoal));

            // Act
            var ex = Assert.Throws<GoalExpectationServiceInsertException>(() => goalExpectationService.Add(newGoalExpectation));

            // Assert
            Assert.Equal("Error adding goal expectation.", ex.Message);
        }
        [Fact]
        public void Add_GivenUnexpectedErrorInAddingGoalExpectation_ThrowsGoalExpectationServiceException()
        {
            // Arrange
            var repo = A.Fake<IGoalExpectationRepository>();
            var goalExpectationService = new GoalExpectationService(repo);
            var newGoalExpectation = new GoalExpectation { id = 1, name = "Goal 1" };
            A.CallTo(() => repo.Add(newGoalExpectation)).Throws(new Exception("An unexpected error occurred."));

            // Act
            var ex = Assert.Throws<GoalExpectationServiceException>(() => goalExpectationService.Add(newGoalExpectation));

            // Assert
            Assert.Equal("An unexpected error occurred in GoalExpectationService.", ex.Message);
        }
        [Fact]
        public void Update_GivenGoalExpectationToUpdate_UpdatesGoalExpectation()
        {
            // Arrange
            var repo = A.Fake<IGoalExpectationRepository>();
            var goalExpectationService = new GoalExpectationService(repo);
            var goalExpectationToUpdate = new GoalExpectation { id = 1, name = "Goal 1" };

            // Act
            goalExpectationService.Update(goalExpectationToUpdate);

            // Assert
            A.CallTo(() => repo.Update(goalExpectationToUpdate)).MustHaveHappened();
        }
        [Fact]
        public void Update_GivenErrorInUpdatingGoalExpectation_ThrowsGoalExpectationServiceUpdateException()
        {
            // Arrange
            var repo = A.Fake<IGoalExpectationRepository>();
            var goalExpectationService = new GoalExpectationService(repo);
            var goalExpectationToUpdate = new GoalExpectation { id = 1, name = "Goal 1" };
            var exGoal = new Exception();
            A.CallTo(() => repo.Update(goalExpectationToUpdate)).Throws(new GoalExpectationUpdateException("Error updating goal expectation.", exGoal));

            // Act
            var ex = Assert.Throws<GoalExpectationServiceUpdateException>(() => goalExpectationService.Update(goalExpectationToUpdate));

            // Assert
            Assert.Equal("Error updating goal expectation.", ex.Message);
        }
        [Fact]
        public void Update_GivenUnexpectedErrorInUpdatingGoalExpectation_ThrowsGoalExpectationServiceException()
        {
            // Arrange
            var repo = A.Fake<IGoalExpectationRepository>();
            var goalExpectationService = new GoalExpectationService(repo);
            var goalExpectationToUpdate = new GoalExpectation { id = 1, name = "Goal 1" };
            A.CallTo(() => repo.Update(goalExpectationToUpdate)).Throws(new Exception("An unexpected error occurred."));

            // Act
            var ex = Assert.Throws<GoalExpectationServiceException>(() => goalExpectationService.Update(goalExpectationToUpdate));

            // Assert
            Assert.Equal("An unexpected error occurred in GoalExpectationService.", ex.Message);
        }
        [Fact]
        public void Delete_GivenExistingGoalExpectation_DeletesGoalExpectation()
        {
            // Arrange
            var repo = A.Fake<IGoalExpectationRepository>();
            var goalExpectationService = new GoalExpectationService(repo);
            var id = 1;

            // Act
            goalExpectationService.Delete(id);

            // Assert
            A.CallTo(() => repo.Delete(id)).MustHaveHappened();
        }
        [Fact]
        public void Delete_GivenErrorInDeletingGoalExpectation_ThrowsGoalExpectationServiceDeleteException()
        {
            // Arrange
            var repo = A.Fake<IGoalExpectationRepository>();
            var goalExpectationService = new GoalExpectationService(repo);
            var id = 1;
            var exGoal = new Exception();
            A.CallTo(() => repo.Delete(id)).Throws(new GoalExpectationDeleteException("Error deleting goal expectation.", exGoal));

            // Act
            var ex = Assert.Throws<GoalExpectationServiceDeleteException>(() => goalExpectationService.Delete(id));

            // Assert
            Assert.Equal("Error deleting goal expectation.", ex.Message);
        }
        [Fact]
        public void Delete_GivenUnexpectedErrorInDeletingGoalExpectation_ThrowsGoalExpectationServiceException()
        {
            // Arrange
            var repo = A.Fake<IGoalExpectationRepository>();
            var goalExpectationService = new GoalExpectationService(repo);
            var id = 1;
            A.CallTo(() => repo.Delete(id)).Throws(new Exception("An unexpected error occurred."));

            // Act
            var ex = Assert.Throws<GoalExpectationServiceException>(() => goalExpectationService.Delete(id));

            // Assert
            Assert.Equal("An unexpected error occurred in GoalExpectationService.", ex.Message);
        }

        [Fact]
        public void GetGoalExpectation_GivenExistingGoalExpectation_ReturnsGoalExpectation()
        {
            // Arrange
            var repo = A.Fake<IGoalExpectationRepository>();
            var goalExpectationService = new GoalExpectationService(repo);
            var id = 1;
            var goalExpectation = new GoalExpectation { id = 1, name = "Goal 1" };
            A.CallTo(() => repo.GetById(id)).Returns(goalExpectation);

            // Act
            var result = goalExpectationService.GetGoalExpectation(id);

            // Assert
            Assert.Equal(goalExpectation, result);
        }
        [Fact]
        public void GetGoalExpectation_GivenErrorInRetrievingGoalExpectation_ThrowsGoalExpectationServiceRetrieveException()
        {
            // Arrange
            var repo = A.Fake<IGoalExpectationRepository>();
            var goalExpectationService = new GoalExpectationService(repo);
            var id = 1;
            A.CallTo(() => repo.GetById(id)).Throws(new GoalExpectationException("Error retrieving goal expectation."));

            // Act
            var ex = Assert.Throws<GoalExpectationServiceRetrieveException>(() => goalExpectationService.GetGoalExpectation(id));

            // Assert
            Assert.Equal("Error retrieving goal expectation.", ex.Message);
        }
        [Fact]
        public void GetGoalExpectation_GivenUnexpectedErrorInRetrievingGoalExpectation_ThrowsGoalExpectationServiceException()
        {
            // Arrange
            var repo = A.Fake<IGoalExpectationRepository>();
            var goalExpectationService = new GoalExpectationService(repo);
            var id = 1;
            A.CallTo(() => repo.GetById(id)).Throws(new Exception("An unexpected error occurred."));

            // Act
            var ex = Assert.Throws<GoalExpectationServiceException>(() => goalExpectationService.GetGoalExpectation(id));

            // Assert
            Assert.Equal("An unexpected error occurred in GoalExpectationService.", ex.Message);
        }
    }
}
