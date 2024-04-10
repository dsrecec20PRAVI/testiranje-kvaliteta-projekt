using System;

namespace BusinessLayer.Exceptions {
    /// <summary>
    /// Represents a business layer exception related to intake goals.
    /// </summary>
    /// <author>dsrecec20</author>
    public class IntakeGoalServiceException : BusinessException {
        /// <summary>
        /// Initializes a new instance of the IntakeGoalServiceException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public IntakeGoalServiceException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the IntakeGoalServiceException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public IntakeGoalServiceException(string message, Exception innerException) : base(message, innerException) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the update of intake goals in the business layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class IntakeGoalServiceUpdateException : IntakeGoalServiceException {
        /// <summary>
        /// Initializes a new instance of the IntakeGoalServiceUpdateException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception related to intake goal updates in the data layer.</param>
        /// <author>dsrecec20</author>
        public IntakeGoalServiceUpdateException(string message, DataLayer.Exceptions.IntakeGoalUpdateException ex) : base(message) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the insertion of intake goals in the business layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class IntakeGoalServiceInsertException : IntakeGoalServiceException {
        /// <summary>
        /// Initializes a new instance of the IntakeGoalServiceInsertException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception related to intake goal insertions in the data layer.</param>
        /// <author>dsrecec20</author>
        public IntakeGoalServiceInsertException(string message, DataLayer.Exceptions.IntakeGoalInsertException ex) : base(message) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the deletion of intake goals in the business layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class IntakeGoalServiceDeleteException : IntakeGoalServiceException {
        /// <summary>
        /// Initializes a new instance of the IntakeGoalServiceDeleteException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception related to intake goal deletions in the data layer.</param>
        /// <author>dsrecec20</author>
        public IntakeGoalServiceDeleteException(string message, DataLayer.Exceptions.IntakeGoalDeleteException ex) : base(message) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the retrieval of intake goals in the business layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class IntakeGoalServiceRetrieveException : IntakeGoalServiceException {
        /// <summary>
        /// Initializes a new instance of the IntakeGoalServiceRetrieveException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public IntakeGoalServiceRetrieveException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the IntakeGoalServiceRetrieveException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public IntakeGoalServiceRetrieveException(string message, Exception innerException) : base(message, innerException) {
        }
    }
}
