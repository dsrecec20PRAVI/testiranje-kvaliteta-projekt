using System;

namespace BusinessLayer.Exceptions {
    /// <summary>
    /// Represents a business layer exception related to food.
    /// </summary>
    /// <author>dsrecec20</author>
    public class FoodServiceException : BusinessException {
        /// <summary>
        /// Initializes a new instance of the FoodServiceException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public FoodServiceException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the FoodServiceException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public FoodServiceException(string message, Exception innerException) : base(message, innerException) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the update of food in the business layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class FoodServiceUpdateException : FoodServiceException {
        /// <summary>
        /// Initializes a new instance of the FoodServiceUpdateException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception related to food updates in the data layer.</param>
        /// <author>dsrecec20</author>
        public FoodServiceUpdateException(string message, DataLayer.Exceptions.FoodUpdateException ex) : base(message) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the insertion of food in the business layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class FoodServiceInsertException : FoodServiceException {
        /// <summary>
        /// Initializes a new instance of the FoodServiceInsertException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception related to food insertions in the data layer.</param>
        /// <author>dsrecec20</author>
        public FoodServiceInsertException(string message, DataLayer.Exceptions.FoodInsertException ex) : base(message) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the deletion of food in the business layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class FoodServiceDeleteException : FoodServiceException {
        /// <summary>
        /// Initializes a new instance of the FoodServiceDeleteException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception related to food deletions in the data layer.</param>
        /// <author>dsrecec20</author>
        public FoodServiceDeleteException(string message, DataLayer.Exceptions.FoodDeleteException ex) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the FoodServiceDeleteException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public FoodServiceDeleteException(string message, Exception innerException) : base(message, innerException) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the retrieval of food in the business layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class FoodServiceRetrieveException : FoodServiceException {
        /// <summary>
        /// Initializes a new instance of the FoodServiceRetrieveException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public FoodServiceRetrieveException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the FoodServiceRetrieveException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public FoodServiceRetrieveException(string message, Exception innerException) : base(message, innerException) {
        }
    }
}
