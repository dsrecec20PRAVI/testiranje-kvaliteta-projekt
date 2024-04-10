using System;

namespace DataLayer.Exceptions {
    /// <summary>
    /// Represents a generic exception related to measuring units within the data layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class MeasuringUnitException : DataLayerException {
        /// <summary>
        /// Initializes a new instance of the MeasuringUnitException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public MeasuringUnitException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the MeasuringUnitException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public MeasuringUnitException(string message, Exception ex) : base(message) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the deletion of measuring units.
    /// </summary>
    /// <author>dsrecec20</author>
    public class MeasuringUnitDeleteException : MeasuringUnitException {
        private Exception ex;

        /// <summary>
        /// Initializes a new instance of the MeasuringUnitDeleteException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public MeasuringUnitDeleteException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the MeasuringUnitDeleteException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public MeasuringUnitDeleteException(string message, Exception ex) : this(message) {
            this.ex = ex;
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the update of measuring units.
    /// </summary>
    /// <author>dsrecec20</author>
    public class MeasuringUnitUpdateException : MeasuringUnitException {
        private Exception ex;

        /// <summary>
        /// Initializes a new instance of the MeasuringUnitUpdateException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public MeasuringUnitUpdateException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the MeasuringUnitUpdateException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public MeasuringUnitUpdateException(string message, Exception ex) : this(message) {
            this.ex = ex;
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the insertion of measuring units.
    /// </summary>
    /// <author>dsrecec20</author>
    public class MeasuringUnitInsertException : MeasuringUnitException {
        private Exception ex;

        /// <summary>
        /// Initializes a new instance of the MeasuringUnitInsertException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public MeasuringUnitInsertException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the MeasuringUnitInsertException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public MeasuringUnitInsertException(string message, Exception ex) : base(message) {
            this.ex = ex;
        }
    }
}
