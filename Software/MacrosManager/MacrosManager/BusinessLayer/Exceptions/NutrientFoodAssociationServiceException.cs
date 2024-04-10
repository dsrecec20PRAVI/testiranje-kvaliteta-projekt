using System;

namespace BusinessLayer.Exceptions {
    /// <summary>
    /// Represents a business layer exception related to nutrient-food associations.
    /// </summary>
    /// <author>dsrecec20</author>
    public class NutrientFoodAssociationServiceException : BusinessException {
        /// <summary>
        /// Initializes a new instance of the NutrientFoodAssociationServiceException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public NutrientFoodAssociationServiceException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the NutrientFoodAssociationServiceException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public NutrientFoodAssociationServiceException(string message, Exception innerException) : base(message, innerException) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the update of nutrient-food associations in the business layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class NutrientFoodAssociationServiceUpdateException : NutrientFoodAssociationServiceException {
        /// <summary>
        /// Initializes a new instance of the NutrientFoodAssociationServiceUpdateException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception related to nutrient-food association updates in the data layer.</param>
        /// <author>dsrecec20</author>
        public NutrientFoodAssociationServiceUpdateException(string message, DataLayer.Exceptions.NutrientFoodAssociationUpdateException ex) : base(message) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the insertion of nutrient-food associations in the business layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class NutrientFoodAssociationServiceInsertException : NutrientFoodAssociationServiceException {
        /// <summary>
        /// Initializes a new instance of the NutrientFoodAssociationServiceInsertException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception related to nutrient-food association insertions in the data layer.</param>
        /// <author>dsrecec20</author>
        public NutrientFoodAssociationServiceInsertException(string message, DataLayer.Exceptions.NutrientFoodAssociationInsertException ex) : base(message) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the deletion of nutrient-food associations in the business layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class NutrientFoodAssociationServiceDeleteException : NutrientFoodAssociationServiceException {
        /// <summary>
        /// Initializes a new instance of the NutrientFoodAssociationServiceDeleteException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception related to nutrient-food association deletions in the data layer.</param>
        /// <author>dsrecec20</author>
        public NutrientFoodAssociationServiceDeleteException(string message, DataLayer.Exceptions.NutrientFoodAssociationDeleteException ex) : base(message) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the retrieval of nutrient-food associations in the business layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class NutrientFoodAssociationServiceRetrieveException : NutrientFoodAssociationServiceException {
        /// <summary>
        /// Initializes a new instance of the NutrientFoodAssociationServiceRetrieveException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception related to nutrient-food association retrievals in the data layer.</param>
        /// <author>dsrecec20</author>
        public NutrientFoodAssociationServiceRetrieveException(string message, DataLayer.Exceptions.NutrientFoodAssociationDeleteException ex) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the NutrientFoodAssociationServiceRetrieveException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="innerException">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public NutrientFoodAssociationServiceRetrieveException(string message, Exception innerException) : base(message, innerException) {
        }
    }
}
