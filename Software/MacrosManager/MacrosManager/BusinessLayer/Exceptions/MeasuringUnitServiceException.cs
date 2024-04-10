using System;

namespace BusinessLayer.Exceptions {
    /// <summary>
    /// Represents a business layer exception related to measuring units.
    /// </summary>
    /// <author>dsrecec20</author>
    public class MeasuringUnitServiceException : BusinessException {
        /// <summary>
        /// Initializes a new instance of the MeasuringUnitServiceException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public MeasuringUnitServiceException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the MeasuringUnitServiceException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public MeasuringUnitServiceException(string message, Exception innerException) : base(message, innerException) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the update of measuring units in the business layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class MeasuringUnitServiceUpdateException : MeasuringUnitServiceException {
        /// <summary>
        /// Initializes a new instance of the MeasuringUnitServiceUpdateException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception related to measuring unit updates in the data layer.</param>
        /// <author>dsrecec20</author>
        public MeasuringUnitServiceUpdateException(string message, DataLayer.Exceptions.MeasuringUnitUpdateException ex) : base(message) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the insertion of measuring units in the business layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class MeasuringUnitServiceInsertException : MeasuringUnitServiceException {
        /// <summary>
        /// Initializes a new instance of the MeasuringUnitServiceInsertException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception related to measuring unit insertions in the data layer.</param>
        /// <author>dsrecec20</author>
        public MeasuringUnitServiceInsertException(string message, DataLayer.Exceptions.MeasuringUnitInsertException ex) : base(message) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the deletion of measuring units in the business layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class MeasuringUnitServiceDeleteException : MeasuringUnitServiceException {
        /// <summary>
        /// Initializes a new instance of the MeasuringUnitServiceDeleteException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception related to measuring unit deletions in the data layer.</param>
        /// <author>dsrecec20</author>
        public MeasuringUnitServiceDeleteException(string message, DataLayer.Exceptions.MeasuringUnitDeleteException ex) : base(message) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the retrieval of measuring units in the business layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class MeasuringUnitServiceRetrieveException : MeasuringUnitServiceException {
        /// <summary>
        /// Initializes a new instance of the MeasuringUnitServiceRetrieveException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public MeasuringUnitServiceRetrieveException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the MeasuringUnitServiceRetrieveException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public MeasuringUnitServiceRetrieveException(string message, Exception innerException) : base(message, innerException) {
        }
    }
}
