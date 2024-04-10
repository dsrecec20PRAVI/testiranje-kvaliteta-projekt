using System;

namespace DataLayer.Exceptions {
    /// <summary>
    /// Represents a generic exception related to goal expectations within the data layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class GoalExpectationException : DataLayerException {
        /// <summary>
        /// Initializes a new instance of the GoalExpectationException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public GoalExpectationException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the GoalExpectationException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public GoalExpectationException(string message, Exception ex) : base(message) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the deletion of goal expectations.
    /// </summary>
    /// <author>dsrecec20</author>
    public class GoalExpectationDeleteException : GoalExpectationException {
        private Exception ex;

        /// <summary>
        /// Initializes a new instance of the GoalExpectationDeleteException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public GoalExpectationDeleteException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the GoalExpectationDeleteException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public GoalExpectationDeleteException(string message, Exception ex) : this(message) {
            this.ex = ex;
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the update of goal expectations.
    /// </summary>
    /// <author>dsrecec20</author>
    public class GoalExpectationUpdateException : GoalExpectationException {
        private Exception ex;

        /// <summary>
        /// Initializes a new instance of the GoalExpectationUpdateException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public GoalExpectationUpdateException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the GoalExpectationUpdateException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public GoalExpectationUpdateException(string message, Exception ex) : this(message) {
            this.ex = ex;
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the insertion of goal expectations.
    /// </summary>
    /// <author>dsrecec20</author>
    public class GoalExpectationInsertException : GoalExpectationException {
        /// <summary>
        /// Initializes a new instance of the GoalExpectationInsertException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public GoalExpectationInsertException(string message, Exception ex) : base(message) {
        }
    }
}
