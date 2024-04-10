using System;

namespace BusinessLayer.Exceptions {
    /// <summary>
    /// Represents a business layer exception related to intake types.
    /// </summary>
    /// <author>dsrecec20</author>
    public class IntakeTypeServiceException : BusinessException {
        /// <summary>
        /// Initializes a new instance of the IntakeTypeServiceException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public IntakeTypeServiceException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the IntakeTypeServiceException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public IntakeTypeServiceException(string message, Exception innerException) : base(message, innerException) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the update of intake types in the business layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class IntakeTypeServiceUpdateException : IntakeTypeServiceException {
        /// <summary>
        /// Initializes a new instance of the IntakeTypeServiceUpdateException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception related to intake type updates in the data layer.</param>
        /// <author>dsrecec20</author>
        public IntakeTypeServiceUpdateException(string message, DataLayer.Exceptions.IntakeTypeUpdateException ex) : base(message) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the insertion of intake types in the business layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class IntakeTypeServiceInsertException : IntakeTypeServiceException {
        /// <summary>
        /// Initializes a new instance of the IntakeTypeServiceInsertException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception related to intake type insertions in the data layer.</param>
        /// <author>dsrecec20</author>
        public IntakeTypeServiceInsertException(string message, DataLayer.Exceptions.IntakeTypeInsertException ex) : base(message) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the deletion of intake types in the business layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class IntakeTypeServiceDeleteException : IntakeTypeServiceException {
        /// <summary>
        /// Initializes a new instance of the IntakeTypeServiceDeleteException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception related to intake type deletions in the data layer.</param>
        /// <author>dsrecec20</author>
        public IntakeTypeServiceDeleteException(string message, DataLayer.Exceptions.IntakeTypeDeleteException ex) : base(message) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the retrieval of intake types in the business layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class IntakeTypeServiceRetrieveException : IntakeTypeServiceException {
        /// <summary>
        /// Initializes a new instance of the IntakeTypeServiceRetrieveException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public IntakeTypeServiceRetrieveException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the IntakeTypeServiceRetrieveException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public IntakeTypeServiceRetrieveException(string message, Exception innerException) : base(message, innerException) {
        }
    }
}
