namespace CPPA.DROP.Consumer.UI.Services
{
    public abstract class ApiService
    {
        // TODO: add a way to differentiate between a development and production environment, and modify the error message
        // based on this
        public string GenerateErrorMessage(HttpResponseMessage response)
        {

            var errorMessage = "";

            if (response != null)
            {
                errorMessage = $"Status Code: {response.StatusCode}\n" +
                    $"Reason: {response.ReasonPhrase}\n";


                if (response.Content != null)
                {
                    var errorContent = response.Content.ReadAsStringAsync().Result;
                    errorMessage += $"Message: {errorContent}\n";
                }
            }

            return errorMessage;
        }
    }
}