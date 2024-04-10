using System;

namespace BusinessLayer.Exceptions {
    /// <summary>
    /// Represents an exception specific to the business layer for biometric operations,
    /// derived from the BusinessException.
    /// </summary>
    /// <author>dsrecec20</author>
    public class BiometricServiceException : BusinessException {
        /// <summary>
        /// Initializes a new instance of the BiometricServiceException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public BiometricServiceException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the BiometricServiceException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public BiometricServiceException(string message, Exception innerException) : base(message, innerException) {
        }
    }

    /// <summary>
    /// Represents an exception for the business layer when there is an issue updating biometrics,
    /// derived from BiometricServiceException.
    /// </summary>
    /// <author>dsrecec20</author>
    public class BiometricServiceUpdateException : BiometricServiceException {
        /// <summary>
        /// Initializes a new instance of the BiometricServiceUpdateException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public BiometricServiceUpdateException(string message, DataLayer.Exceptions.BiometricUpdateException ex) : base(message, ex) {
        }
    }

    /// <summary>
    /// Represents an exception for the business layer when there is an issue inserting biometrics,
    /// derived from BiometricServiceException.
    /// </summary>
    /// <author>dsrecec20</author>
    public class BiometricServiceInsertException : BiometricServiceException {
        /// <summary>
        /// Initializes a new instance of the BiometricServiceInsertException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public BiometricServiceInsertException(string message, DataLayer.Exceptions.BiometricInsertException ex) : base(message, ex) {
        }
    }

    /// <summary>
    /// Represents an exception for the business layer when there is an issue deleting biometrics,
    /// derived from BiometricServiceException.
    /// </summary>
    /// <author>dsrecec20</author>
    public class BiometricServiceDeleteException : BiometricServiceException {
        /// <summary>
        /// Initializes a new instance of the BiometricServiceDeleteException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public BiometricServiceDeleteException(string message, DataLayer.Exceptions.BiometricDeleteException ex) : base(message, ex) {
        }
    }

    /// <summary>
    /// Represents an exception for the business layer when there is an issue retrieving biometrics,
    /// derived from BiometricServiceException.
    /// </summary>
    /// <author>dsrecec20</author>
    public class BiometricServiceRetrieveException : BiometricServiceException {
        /// <summary>
        /// Initializes a new instance of the BiometricServiceRetrieveException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public BiometricServiceRetrieveException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the BiometricServiceRetrieveException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public BiometricServiceRetrieveException(string message, Exception innerException) : base(message, innerException) {
        }
    }
}
