using System;

namespace DataLayer.Exceptions {
    /// <summary>
    /// Represents a generic exception related to food within the data layer.
    /// </summary>
    public class FoodException : DataLayerException {
        /// <summary>
        /// Initializes a new instance of the FoodException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public FoodException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the FoodException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public FoodException(string message, Exception ex) : base(message) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the deletion of food items.
    /// </summary>
    /// <author>dsrecec20</author>
    public class FoodDeleteException : FoodException {
        /// <summary>
        /// Initializes a new instance of the FoodDeleteException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public FoodDeleteException(string message, Exception ex) : base(message) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the update of food items.
    /// </summary>
    /// <author>dsrecec20</author>
    public class FoodUpdateException : FoodException {
        /// <summary>
        /// Initializes a new instance of the FoodUpdateException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public FoodUpdateException(string message, Exception ex) : base(message) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the insertion of food items.
    /// </summary>
    /// <author>dsrecec20</author>
    public class FoodInsertException : FoodException {
        /// <summary>
        /// Initializes a new instance of the FoodInsertException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public FoodInsertException(string message, Exception ex) : base(message) {
        }
    }
}
