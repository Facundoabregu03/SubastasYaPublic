using FluentValidation.Results;

namespace Application.Common.Exceptions
{
    public class ValidationException:Exception
    {
        public IDictionary<string, string[]> Errors { get; }
        public ValidationException(): base("one or more validation errors ocurred.")
        {
            Errors = new Dictionary<string, string[]>();
        }
        public ValidationException(IEnumerable<ValidationFailure> errors): this()
        {
            Errors = errors.GroupBy(e => e.PropertyName, e => e.ErrorMessage)
                .ToDictionary(failureGroup => failureGroup.Key, failureGroup => failureGroup.ToArray());
        }
        public ValidationException(string propertyName, string errorMessage): this()
        {
            Errors.Add(propertyName, new[] { errorMessage });
        }
    }
}
