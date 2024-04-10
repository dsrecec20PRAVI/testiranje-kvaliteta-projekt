using System;

namespace DataLayer.Exceptions {
    /// <summary>
    /// Represents a generic exception related to intake logs within the data layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class IntakeLogException : DataLayerException {
        /// <summary>
        /// Initializes a new instance of the IntakeLogException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public IntakeLogException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the IntakeLogException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public IntakeLogException(string message, Exception ex) : base(message) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the deletion of intake logs.
    /// </summary>
    /// <author>dsrecec20</author>
    public class IntakeLogDeleteException : IntakeLogException {
        private Exception ex;

        /// <summary>
        /// Initializes a new instance of the IntakeLogDeleteException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public IntakeLogDeleteException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the IntakeLogDeleteException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public IntakeLogDeleteException(string message, Exception ex) : this(message) {
            this.ex = ex;
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the update of intake logs.
    /// </summary>
    /// <author>dsrecec20</author>
    public class IntakeLogUpdateException : IntakeLogException {
        private Exception ex;

        /// <summary>
        /// Initializes a new instance of the IntakeLogUpdateException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public IntakeLogUpdateException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the IntakeLogUpdateException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public IntakeLogUpdateException(string message, Exception ex) : this(message) {
            this.ex = ex;
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the insertion of intake logs.
    /// </summary>
    /// <author>dsrecec20</author>
    public class IntakeLogInsertException : IntakeLogException {
        /// <summary>
        /// Initializes a new instance of the IntakeLogInsertException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public IntakeLogInsertException(string message, Exception ex) : base(message) {
        }
    }
}
