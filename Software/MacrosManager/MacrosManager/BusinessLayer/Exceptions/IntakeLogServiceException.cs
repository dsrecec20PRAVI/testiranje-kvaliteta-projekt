using System;

namespace BusinessLayer.Exceptions {
    /// <summary>
    /// Represents a business layer exception related to intake logs.
    /// </summary>
    /// <author>dsrecec20</author>
    public class IntakeLogServiceException : BusinessException {
        /// <summary>
        /// Initializes a new instance of the IntakeLogServiceException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public IntakeLogServiceException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the IntakeLogServiceException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public IntakeLogServiceException(string message, Exception innerException) : base(message, innerException) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the update of intake logs in the business layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class IntakeLogServiceUpdateException : IntakeLogServiceException {
        /// <summary>
        /// Initializes a new instance of the IntakeLogServiceUpdateException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception related to intake log updates in the data layer.</param>
        /// <author>dsrecec20</author>
        public IntakeLogServiceUpdateException(string message, DataLayer.Exceptions.IntakeLogUpdateException ex) : base(message) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the insertion of intake logs in the business layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class IntakeLogServiceInsertException : IntakeLogServiceException {
        /// <summary>
        /// Initializes a new instance of the IntakeLogServiceInsertException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception related to intake log insertions in the data layer.</param>
        /// <author>dsrecec20</author>
        public IntakeLogServiceInsertException(string message, DataLayer.Exceptions.IntakeLogInsertException ex) : base(message) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the deletion of intake logs in the business layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class IntakeLogServiceDeleteException : IntakeLogServiceException {
        /// <summary>
        /// Initializes a new instance of the IntakeLogServiceDeleteException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception related to intake log deletions in the data layer.</param>
        /// <author>dsrecec20</author>
        public IntakeLogServiceDeleteException(string message, DataLayer.Exceptions.IntakeLogDeleteException ex) : base(message) {
        }
    }
}
