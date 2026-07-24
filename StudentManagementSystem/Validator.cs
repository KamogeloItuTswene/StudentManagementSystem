using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace StudentManagementSystem
{
    public static class DataAnnotationValidator
    {
        public static (bool IsValid, List<ValidationResult> Errors) Validate(object model)
        {
            var context = new ValidationContext(model, serviceProvider: null, items: null);
            var results = new List<ValidationResult>();

            // validateAllProperties: true checks all attributes, not just [Required]
            bool isValid = Validator.TryValidateObject(model, context, results, validateAllProperties: true);

            return (isValid, results);
        }
    }
}
