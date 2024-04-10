using System;

namespace DataLayer.Exceptions {
    /// <summary>
    /// Represents a generic exception related to intake types within the data layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class IntakeTypeException : DataLayerException {
        /// <summary>
        /// Initializes a new instance of the IntakeTypeException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        public IntakeTypeException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the IntakeTypeException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        public IntakeTypeException(string message, Exception ex) : base(message) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the deletion of intake types.
    /// </summary>
    /// <author>dsrecec20</author>
    public class IntakeTypeDeleteException : IntakeTypeException {
        private Exception ex;

        /// <summary>
        /// Initializes a new instance of the IntakeTypeDeleteException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        public IntakeTypeDeleteException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the IntakeTypeDeleteException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        public IntakeTypeDeleteException(string message, Exception ex) : this(message) {
            this.ex = ex;
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the update of intake types.
    /// </summary>
    /// <author>dsrecec20</author>
    public class IntakeTypeUpdateException : IntakeTypeException {
        private Exception ex;

        /// <summary>
        /// Initializes a new instance of the IntakeTypeUpdateException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        public IntakeTypeUpdateException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the IntakeTypeUpdateException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        public IntakeTypeUpdateException(string message, Exception ex) : this(message) {
            this.ex = ex;
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the insertion of intake types.
    /// </summary>
    /// <author>dsrecec20</author>
    public class IntakeTypeInsertException : IntakeTypeException {
        /// <summary>
        /// Initializes a new instance of the IntakeTypeInsertException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        public IntakeTypeInsertException(string message, Exception ex) : base(message) {
        }
    }
}
