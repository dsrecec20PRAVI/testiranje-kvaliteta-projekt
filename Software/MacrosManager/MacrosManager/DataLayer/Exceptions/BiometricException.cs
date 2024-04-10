using System;

namespace DataLayer.Exceptions {
    /// <summary>
    /// Represents a generic exception related to biometrics within the data layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class BiometricException : DataLayerException {
        /// <summary>
        /// Initializes a new instance of the BiometricException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public BiometricException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the BiometricException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public BiometricException(string message, Exception ex) : base(message) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the deletion of biometric data.
    /// </summary>
    /// <author>dsrecec20</author>
    public class BiometricDeleteException : BiometricException {
        private Exception ex;

        /// <summary>
        /// Initializes a new instance of the BiometricDeleteException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        public BiometricDeleteException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the BiometricDeleteException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public BiometricDeleteException(string message, Exception ex) : this(message) {
            this.ex = ex;
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the update of biometric data.
    /// </summary>
    /// <author>dsrecec20</author>
    public class BiometricUpdateException : BiometricException {
        private Exception ex;

        /// <summary>
        /// Initializes a new instance of the BiometricUpdateException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public BiometricUpdateException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the BiometricUpdateException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public BiometricUpdateException(string message, Exception ex) : this(message) {
            this.ex = ex;
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the insertion of biometric data.
    /// </summary>
    /// <author>dsrecec20</author>
    public class BiometricInsertException : BiometricException {
        /// <summary>
        /// Initializes a new instance of the BiometricInsertException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public BiometricInsertException(string message, Exception ex) : base(message) {
        }
    }
}
