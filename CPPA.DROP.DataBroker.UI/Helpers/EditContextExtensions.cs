using FluentValidation;
using Microsoft.AspNetCore.Components.Forms;

namespace CPPA.DROP.DataBroker.UI.Helpers
{
    public static class EditContextExtensions
    {
        public static void SetFluentValidator<T>(this EditContext editContext, IValidator<T> validator)
        {
            if (editContext == null)
                throw new ArgumentNullException(nameof(editContext));

            if (validator == null)
                throw new ArgumentNullException(nameof(validator));

            var messages = new ValidationMessageStore(editContext);

            editContext.OnValidationRequested += async (sender, args) =>
            {
                messages.Clear();
                var ctx = new ValidationContext<T>((T)editContext.Model);
                var result = await validator.ValidateAsync(ctx);

                foreach (var error in result.Errors)
                {
                    var fieldIdentifier = new FieldIdentifier(editContext.Model, error.PropertyName);
                    messages.Add(fieldIdentifier, error.ErrorMessage);
                }

                editContext.NotifyValidationStateChanged();
            };

            editContext.OnFieldChanged += async (sender, args) =>
            {
                messages.Clear(args.FieldIdentifier);

                var ctx = new ValidationContext<T>((T)editContext.Model);
                var result = await validator.ValidateAsync(ctx);

                var errors = result.Errors
                    .Where(e => e.PropertyName == args.FieldIdentifier.FieldName);

                foreach (var error in errors)
                {
                    messages.Add(args.FieldIdentifier, error.ErrorMessage);
                }

                editContext.NotifyValidationStateChanged();
            };
        }
    }
}
