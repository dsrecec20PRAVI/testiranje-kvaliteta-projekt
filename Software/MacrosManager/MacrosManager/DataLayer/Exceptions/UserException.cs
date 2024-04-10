using System;

namespace DataLayer.Exceptions {
    /// <summary>
    /// Represents a generic exception related to user operations within the data layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class UserException : DataLayerException {
        /// <summary>
        /// Initializes a new instance of the UserException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public UserException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the UserException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public UserException(string message, Exception innerException) : base(message, innerException) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the deletion of user data.
    /// </summary>
    /// <author>dsrecec20</author>
    public class UserDeleteException : UserException {
        private Exception ex;

        /// <summary>
        /// Initializes a new instance of the UserDeleteException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public UserDeleteException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the UserDeleteException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public UserDeleteException(string message, Exception ex) : this(message) {
            this.ex = ex;
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the update of user data.
    /// </summary>
    /// <author>dsrecec20</author>
    public class UserUpdateException : UserException {
        private Exception ex;

        /// <summary>
        /// Initializes a new instance of the UserUpdateException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public UserUpdateException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the UserUpdateException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public UserUpdateException(string message, Exception ex) : this(message) {
            this.ex = ex;
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the insertion of user data.
    /// </summary>
    /// <author>dsrecec20</author>
    public class UserInsertException : UserException {
        private Exception ex;

        /// <summary>
        /// Initializes a new instance of the UserInsertException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public UserInsertException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the UserInsertException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public UserInsertException(string message, Exception ex) : this(message) {
            this.ex = ex;
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors when a user already exists.
    /// </summary>
    /// <author>dsrecec20</author>
    public class UserExistsException : UserException {
        private Exception ex;

        /// <summary>
        /// Initializes a new instance of the UserExistsException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public UserExistsException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the UserExistsException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public UserExistsException(string message, Exception ex) : this(message) {
            this.ex = ex;
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during user authentication.
    /// </summary>
    /// <author>dsrecec20</author>
    public class UserAuthenticationException : UserException {
        private Exception ex;

        /// <summary>
        /// Initializes a new instance of the UserAuthenticationException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public UserAuthenticationException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the UserAuthenticationException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public UserAuthenticationException(string message, Exception ex) : this(message) {
            this.ex = ex;
        }
    }
}
