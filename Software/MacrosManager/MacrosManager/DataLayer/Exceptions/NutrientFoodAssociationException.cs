using System;

namespace DataLayer.Exceptions {
    /// <summary>
    /// Represents a generic exception related to nutrient-food associations within the data layer.
    /// </summary>
    /// <author>dsrecec20</author>
    public class NutrientFoodAssociationException : DataLayerException {
        /// <summary>
        /// Initializes a new instance of the NutrientFoodAssociationException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public NutrientFoodAssociationException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the NutrientFoodAssociationException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public NutrientFoodAssociationException(string message, Exception ex) : base(message) {
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the deletion of nutrient-food associations.
    /// </summary>
    /// <author>dsrecec20</author>
    public class NutrientFoodAssociationDeleteException : NutrientFoodAssociationException {
        private Exception ex;

        /// <summary>
        /// Initializes a new instance of the NutrientFoodAssociationDeleteException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public NutrientFoodAssociationDeleteException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the NutrientFoodAssociationDeleteException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public NutrientFoodAssociationDeleteException(string message, Exception ex) : this(message) {
            this.ex = ex;
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the update of nutrient-food associations.
    /// </summary>
    /// <author>dsrecec20</author>
    public class NutrientFoodAssociationUpdateException : NutrientFoodAssociationException {
        private Exception ex;

        /// <summary>
        /// Initializes a new instance of the NutrientFoodAssociationUpdateException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <author>dsrecec20</author>
        public NutrientFoodAssociationUpdateException(string message) : base(message) {
        }

        /// <summary>
        /// Initializes a new instance of the NutrientFoodAssociationUpdateException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public NutrientFoodAssociationUpdateException(string message, Exception ex) : this(message) {
            this.ex = ex;
        }
    }

    /// <summary>
    /// Represents an exception specifically for errors during the insertion of nutrient-food associations.
    /// </summary>
    /// <author>dsrecec20</author>
    public class NutrientFoodAssociationInsertException : NutrientFoodAssociationException {
        /// <summary>
        /// Initializes a new instance of the NutrientFoodAssociationInsertException class with a specified error message
        /// and a reference to the inner exception that is the cause of this exception.
        /// </summary>
        /// <param name="message">The error message that explains the reason for the exception.</param>
        /// <param name="ex">The exception that is the cause of the current exception.</param>
        /// <author>dsrecec20</author>
        public NutrientFoodAssociationInsertException(string message, Exception ex) : base(message) {
        }
    }
}
