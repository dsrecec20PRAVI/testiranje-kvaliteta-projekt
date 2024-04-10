using System;

namespace BusinessLayer.Exceptions {
    /// <summary>
    /// Represents a business layer exception related to goal expectations.
    /// </summary>
    /// <author>dsrecec20</author>
    public class GoalExpectationServiceException : BusinessException {
        /// <summary>
        /// Initializes a new instance of the GoalExpectationServiceException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public GoalExpectationServiceException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the GoalExpectationServiceException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public GoalExpectationServiceException(string message, Exception innerException) : base(message, innerException) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the update of goal expectations in the business layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class GoalExpectationServiceUpdateException : GoalExpectationServiceException {
        /// <summary>
        /// Initializes a new instance of the GoalExpectationServiceUpdateException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception related to goal expectation updates in the data layer.</param>
        /// <author>dsrecec20</author>
        public GoalExpectationServiceUpdateException(string message, DataLayer.Exceptions.GoalExpectationUpdateException ex) : base(message) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the insertion of goal expectations in the business layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class GoalExpectationServiceInsertException : GoalExpectationServiceException {
        /// <summary>
        /// Initializes a new instance of the GoalExpectationServiceInsertException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception related to goal expectation insertions in the data layer.</param>
        /// <author>dsrecec20</author>
        public GoalExpectationServiceInsertException(string message, DataLayer.Exceptions.GoalExpectationInsertException ex) : base(message) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the deletion of goal expectations in the business layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class GoalExpectationServiceDeleteException : GoalExpectationServiceException {
        /// <summary>
        /// Initializes a new instance of the GoalExpectationServiceDeleteException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception related to goal expectation deletions in the data layer.</param>
        /// <author>dsrecec20</author>
        public GoalExpectationServiceDeleteException(string message, DataLayer.Exceptions.GoalExpectationDeleteException ex) : base(message) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the retrieval of goal expectations in the business layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class GoalExpectationServiceRetrieveException : GoalExpectationServiceException {
        /// <summary>
        /// Initializes a new instance of the GoalExpectationServiceRetrieveException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public GoalExpectationServiceRetrieveException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the GoalExpectationServiceRetrieveException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public GoalExpectationServiceRetrieveException(string message, Exception innerException) : base(message, innerException) {
        }
    }
}
