using System;

namespace BusinessLayer.Exceptions {
    /// <summary>
    /// Represents an exception specific to the business layer for biometrics logs operations,
    /// derived from the BusinessException.
    /// </summary>
    /// <author>dsrecec20</author>
    public class BiometricsLogsServiceException : BusinessException {
        /// <summary>
        /// Initializes a new instance of the BiometricsLogsServiceException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public BiometricsLogsServiceException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the BiometricsLogsServiceException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public BiometricsLogsServiceException(string message, Exception innerException) : base(message, innerException) {
        }
    }

    /// <summary>
    /// Represents an exception for the business layer when there is an issue updating biometrics logs,
    /// derived from BiometricsLogsServiceException.
    /// </summary>
    /// <author>dsrecec20</author>
    public class BiometricsLogsServiceUpdateException : BiometricsLogsServiceException {
        /// <summary>
        /// Initializes a new instance of the BiometricsLogsServiceUpdateException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public BiometricsLogsServiceUpdateException(string message, DataLayer.Exceptions.BiometricsLogUpdateException ex) : base(message, ex) {
        }
    }

    /// <summary>
    /// Represents an exception for the business layer when there is an issue inserting biometrics logs,
    /// derived from BiometricsLogsServiceException.
    /// </summary>
    /// <author>dsrecec20</author>
    public class BiometricsLogsServiceInsertException : BiometricsLogsServiceException {
        /// <summary>
        /// Initializes a new instance of the BiometricsLogsServiceInsertException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public BiometricsLogsServiceInsertException(string message, DataLayer.Exceptions.BiometricsLogInsertException ex) : base(message, ex) {
        }
    }

    /// <summary>
    /// Represents an exception for the business layer when there is an issue deleting biometrics logs,
    /// derived from BiometricsLogsServiceException.
    /// </summary>
    /// <author>dsrecec20</author>
    public class BiometricsLogsServiceDeleteException : BiometricsLogsServiceException {
        /// <summary>
        /// Initializes a new instance of the BiometricsLogsServiceDeleteException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public BiometricsLogsServiceDeleteException(string message, DataLayer.Exceptions.BiometricsLogDeleteException ex) : base(message, ex) {
        }
    }

    /// <summary>
    /// Represents an exception for the business layer when there is an issue retrieving biometrics logs,
    /// derived from BiometricsLogsServiceException.
    /// </summary>
    /// <author>dsrecec20</author>
    public class BiometricsLogsServiceRetrieveException : BiometricsLogsServiceException {
        /// <summary>
        /// Initializes a new instance of the BiometricsLogsServiceRetrieveException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public BiometricsLogsServiceRetrieveException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the BiometricsLogsServiceRetrieveException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public BiometricsLogsServiceRetrieveException(string message, Exception innerException) : base(message, innerException) {
        }
    }
}
