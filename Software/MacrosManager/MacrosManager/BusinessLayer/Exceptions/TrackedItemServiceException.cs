using System;

namespace BusinessLayer.Exceptions {
    /// <summary>
    /// Represents a business layer exception related to tracked items.
    /// </summary>
    public class TrackedItemServiceException : BusinessException {
        /// <summary>
        /// Initializes a new instance of the TrackedItemServiceException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public TrackedItemServiceException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the TrackedItemServiceException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public TrackedItemServiceException(string message, Exception innerException) : base(message, innerException) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the update of tracked items in the business layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class TrackedItemServiceUpdateException : TrackedItemServiceException {
        /// <summary>
        /// Initializes a new instance of the TrackedItemServiceUpdateException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception related to tracked item updates in the data layer.</param>
        /// <author>dsrecec20</author>
        public TrackedItemServiceUpdateException(string message, DataLayer.Exceptions.TrackedItemUpdateException ex) : base(message) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the insertion of tracked items in the business layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class TrackedItemServiceInsertException : TrackedItemServiceException {
        /// <summary>
        /// Initializes a new instance of the TrackedItemServiceInsertException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception related to tracked item insertions in the data layer.</param>
        /// <author>dsrecec20</author>
        public TrackedItemServiceInsertException(string message, DataLayer.Exceptions.TrackedItemInsertException ex) : base(message) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the deletion of tracked items in the business layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class TrackedItemServiceDeleteException : TrackedItemServiceException {
        /// <summary>
        /// Initializes a new instance of the TrackedItemServiceDeleteException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception related to tracked item deletions in the data layer.</param>
        /// <author>dsrecec20</author>
        public TrackedItemServiceDeleteException(string message, DataLayer.Exceptions.TrackedItemDeleteException ex) : base(message) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the retrieval of tracked items in the business layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class TrackedItemServiceRetrieveException : TrackedItemServiceException {
        /// <summary>
        /// Initializes a new instance of the TrackedItemServiceRetrieveException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public TrackedItemServiceRetrieveException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the TrackedItemServiceRetrieveException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public TrackedItemServiceRetrieveException(string message, Exception innerException) : base(message, innerException) {
        }
    }
}
