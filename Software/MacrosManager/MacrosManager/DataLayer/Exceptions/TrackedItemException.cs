using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Exceptions {
    /// <summary>
    /// Represents a generic exception related to tracked items within the data layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class TrackedItemException : DataLayerException {
        /// <summary>
        /// Initializes a new instance of the TrackedItemException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public TrackedItemException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the TrackedItemException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public TrackedItemException(string message, Exception ex) : base(message) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the deletion of tracked items.
    /// </summary>
    /// <author>dsrecec20</author>
    public class TrackedItemDeleteException : TrackedItemException {
        private Exception ex;

        /// <summary>
        /// Initializes a new instance of the TrackedItemDeleteException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public TrackedItemDeleteException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the TrackedItemDeleteException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public TrackedItemDeleteException(string message, Exception ex) : this(message) {
            this.ex = ex;
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the update of tracked items.
    /// </summary>
    /// <author>dsrecec20</author>
    public class TrackedItemUpdateException : TrackedItemException {
        private Exception ex;

        /// <summary>
        /// Initializes a new instance of the TrackedItemUpdateException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public TrackedItemUpdateException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the TrackedItemUpdateException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public TrackedItemUpdateException(string message, Exception ex) : this(message) {
            this.ex = ex;
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the insertion of tracked items.
    /// </summary>
    /// <author>dsrecec20</author>
    public class TrackedItemInsertException : TrackedItemException {
        /// <summary>
        /// Initializes a new instance of the TrackedItemInsertException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public TrackedItemInsertException(string message, Exception ex) : base(message) {
        }
    }
}
