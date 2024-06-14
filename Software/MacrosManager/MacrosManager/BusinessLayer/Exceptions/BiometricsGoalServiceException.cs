using System;

namespace BusinessLayer.Exceptions {
    /// <summary>
    /// Represents an exception specific to the business layer for biometrics goals operations,
    /// derived from the BusinessException.
    /// </summary>
    /// <author>dsrecec20</author>
    public class BiometricsGoalServiceException : BusinessException {
        /// <summary>
        /// Initializes a new instance of the BiometricsGoalServiceException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public BiometricsGoalServiceException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the BiometricsGoalServiceException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public BiometricsGoalServiceException(string message, Exception innerException) : base(message, innerException) {
        }
    }

    /// <summary>
    /// Represents an exception for the business layer when there is an issue updating biometrics goals,
    /// derived from BiometricsGoalServiceException.
    /// </summary>
    /// <author>dsrecec20</author>
    public class BiometricsGoalServiceUpdateException : BiometricsGoalServiceException {
        /// <summary>
        /// Initializes a new instance of the BiometricsGoalServiceUpdateException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public BiometricsGoalServiceUpdateException(string message, DataLayer.Exceptions.BiometricsGoalUpdateException ex) : base(message, ex)
        {
        }
        public BiometricsGoalServiceUpdateException(string message) : base(message)
        {
        }
    }

    /// <summary>
    /// Represents an exception for the business layer when there is an issue inserting biometrics goals,
    /// derived from BiometricsGoalServiceException.
    /// </summary>
    /// <author>dsrecec20</author>
    public class BiometricsGoalServiceInsertException : BiometricsGoalServiceException {
        /// <summary>
        /// Initializes a new instance of the BiometricsGoalServiceInsertException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public BiometricsGoalServiceInsertException(string message, DataLayer.Exceptions.BiometricsGoalInsertException ex) : base(message, ex)
        {
        }
        public BiometricsGoalServiceInsertException(string message) : base(message)
        {
        }
    }

    /// <summary>
    /// Represents an exception for the business layer when there is an issue deleting biometrics goals,
    /// derived from BiometricsGoalServiceException.
    /// </summary>
    /// <author>dsrecec20</author>
    public class BiometricsGoalServiceDeleteException : BiometricsGoalServiceException {
        /// <summary>
        /// Initializes a new instance of the BiometricsGoalServiceDeleteException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public BiometricsGoalServiceDeleteException(string message, DataLayer.Exceptions.BiometricsGoalDeleteException ex) : base(message, ex) {
        }
    }

    /// <summary>
    /// Represents an exception for the business layer when there is an issue retrieving biometrics goals,
    /// derived from BiometricsGoalServiceException.
    /// </summary>
    /// <author>dsrecec20</author>
    public class BiometricsGoalServiceRetrieveException : BiometricsGoalServiceException {
        /// <summary>
        /// Initializes a new instance of the BiometricsGoalServiceRetrieveException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public BiometricsGoalServiceRetrieveException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the BiometricsGoalServiceRetrieveException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public BiometricsGoalServiceRetrieveException(string message, Exception innerException) : base(message, innerException) {
        }
    }
}
