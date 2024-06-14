using System;

namespace DataLayer.Exceptions {
    /// <summary>
    /// Represents a generic exception related to biometrics logs within the data layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class BiometricsLogException : DataLayerException {
        /// <summary>
        /// Initializes a new instance of the BiometricsLogException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public BiometricsLogException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the BiometricsLogException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public BiometricsLogException(string message, Exception ex) : base(message) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the deletion of biometrics logs.
    /// </summary>
    /// <author>dsrecec20</author>
    public class BiometricsLogDeleteException : BiometricsLogException {
        public BiometricsLogDeleteException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the BiometricsLogDeleteException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public BiometricsLogDeleteException(string message, Exception ex) : base(message) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the update of biometrics logs.
    /// </summary>
    /// <author>dsrecec20</author>
    public class BiometricsLogUpdateException : BiometricsLogException {

        /// <summary>
        /// Initializes a new instance of the BiometricsLogUpdateException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public BiometricsLogUpdateException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the BiometricsLogUpdateException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public BiometricsLogUpdateException(string message, Exception ex) : this(message) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the insertion of biometrics logs.
    /// </summary>
    public class BiometricsLogInsertException : BiometricsLogException {
        public BiometricsLogInsertException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the BiometricsLogInsertException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        public BiometricsLogInsertException(string message, Exception ex) : base(message) {
        }
    }
}
