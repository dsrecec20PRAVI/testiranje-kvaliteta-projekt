using System;

namespace DataLayer.Exceptions {
    /// <summary>
    /// Represents a generic exception related to intake goals within the data layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class IntakeGoalException : DataLayerException {
        /// <summary>
        /// Initializes a new instance of the IntakeGoalException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public IntakeGoalException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the IntakeGoalException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public IntakeGoalException(string message, Exception ex) : base(message) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the deletion of intake goals.
    /// </summary>
    /// <author>dsrecec20</author>
    public class IntakeGoalDeleteException : IntakeGoalException {
        private Exception ex;

        /// <summary>
        /// Initializes a new instance of the IntakeGoalDeleteException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public IntakeGoalDeleteException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the IntakeGoalDeleteException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public IntakeGoalDeleteException(string message, Exception ex) : this(message) {
            this.ex = ex;
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the update of intake goals.
    /// </summary>
    /// <author>dsrecec20</author>
    public class IntakeGoalUpdateException : IntakeGoalException {
        private Exception ex;

        /// <summary>
        /// Initializes a new instance of the IntakeGoalUpdateException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public IntakeGoalUpdateException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the IntakeGoalUpdateException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public IntakeGoalUpdateException(string message, Exception ex) : this(message) {
            this.ex = ex;
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the insertion of intake goals.
    /// </summary>
    /// <author>dsrecec20</author>
    public class IntakeGoalInsertException : IntakeGoalException {
        /// <summary>
        /// Initializes a new instance of the IntakeGoalInsertException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public IntakeGoalInsertException(string message, Exception ex) : base(message) {
        }
    }
}
