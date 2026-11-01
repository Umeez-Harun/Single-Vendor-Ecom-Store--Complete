using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceContracts.Helper
{
    public static class InputValidator
    {
        public static bool validateInput(Object? obj)
        {
            if (obj == null)
            {
                return false;
            }
            ValidationContext context = new ValidationContext(obj);
            List<ValidationResult> results = new List<ValidationResult>();

            bool isValid = Validator.TryValidateObject(obj, context, results, true);
            return isValid;
        }
    }
}
