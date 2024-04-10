using System;

namespace DataLayer.Exceptions {
    /// <summary>
    /// Represents a generic exception related to biometrics goals within the data layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class BiometricsGoalException : DataLayerException {
        /// <summary>
        /// Initializes a new instance of the BiometricsGoalException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public BiometricsGoalException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the BiometricsGoalException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public BiometricsGoalException(string message, Exception ex) : base(message) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the deletion of biometrics goals.
    /// </summary>
    /// <author>dsrecec20</author>
    public class BiometricsGoalDeleteException : BiometricsGoalException {
        private Exception ex;

        /// <summary>
        /// Initializes a new instance of the BiometricsGoalDeleteException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public BiometricsGoalDeleteException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the BiometricsGoalDeleteException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public BiometricsGoalDeleteException(string message, Exception ex) : this(message) {
            this.ex = ex;
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the update of biometrics goals.
    /// </summary>
    /// <author>dsrecec20</author>
    public class BiometricsGoalUpdateException : BiometricsGoalException {
        private Exception ex;

        /// <summary>
        /// Initializes a new instance of the BiometricsGoalUpdateException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public BiometricsGoalUpdateException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the BiometricsGoalUpdateException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public BiometricsGoalUpdateException(string message, Exception ex) : this(message) {
            this.ex = ex;
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the insertion of biometrics goals.
    /// </summary>
    /// <author>dsrecec20</author>
    public class BiometricsGoalInsertException : BiometricsGoalException {
        /// <summary>
        /// Initializes a new instance of the BiometricsGoalInsertException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public BiometricsGoalInsertException(string message, Exception ex) : base(message) {
        }
    }
}
