using System;

namespace DataLayer.Exceptions {
    /// <summary>
    /// Represents an exception related to user favorites within the data layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class UserFavoriteException : DataLayerException {
        /// <summary>
        /// Initializes a new instance of the UserFavoriteException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public UserFavoriteException(string message) : base(message) {
        }
        /// <summary>
        /// Initializes a new instance of the UserFavoriteException class with a specified error message and a reference
        /// to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public UserFavoriteException(string message, Exception ex) : base(message) {
        }
    }
    /// <summary>
    /// Represents an exception specifically for errors during the deletion of user favorites.
    /// </summary>
    /// <author>dsrecec20</author>
    public class UserFavoriteDeleteException : UserFavoriteException {
        private Exception ex;
        /// <summary>
        /// Initializes a new instance of the UserFavoriteDeleteException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public UserFavoriteDeleteException(string message) : base(message) {
        }
        /// <summary>
        /// Initializes a new instance of the UserFavoriteDeleteException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public UserFavoriteDeleteException(string message, Exception ex) : this(message) {
            this.ex = ex;
        }
    }
    /// <summary>
    /// Represents an exception specifically for errors during the update of user favorites.
    /// </summary>
    /// <author>dsrecec20</author>
    public class UserFavoriteUpdateException : UserFavoriteException {
        private Exception ex;
        /// <summary>
        /// Initializes a new instance of the UserFavoriteUpdateException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public UserFavoriteUpdateException(string message) : base(message) {
        }
        /// <summary>
        /// Initializes a new instance of the UserFavoriteUpdateException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public UserFavoriteUpdateException(string message, Exception ex) : this(message) {
            this.ex = ex;
        }
    }
    /// <summary>
    /// Represents an exception specifically for errors during the insertion of user favorites.
    /// </summary>
    /// <author>dsrecec20</author>
    public class UserFavoriteInsertException : UserFavoriteException {
        /// <summary>
        /// Initializes a new instance of the UserFavoriteInsertException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public UserFavoriteInsertException(string message, Exception ex) : base(message) {
        }
    }
}
