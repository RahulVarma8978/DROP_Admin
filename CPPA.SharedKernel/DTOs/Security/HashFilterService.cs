namespace CPPA.SharedKernel.DTOs.Security
{
    public class HashFilterService
    {
        public static string ComputeHashFilter(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;
            else if (input.Length < 3)
                return input;
            else if (input.Contains("@"))
                return ComputeEmailFilter(input);
            else
                return $"{input[0]}***{input[^1]}";
        }

        public static string ComputeEmailFilter(string input)
        {
            var atIndex = input.IndexOf('@');
            var dotIndex = input.LastIndexOf('.');

            if (atIndex < 1 || dotIndex < atIndex + 2 || dotIndex + 1 >= input.Length)
                return input; // fallback if format is off

            string localPart = input[0].ToString();
            string localPart2 = input[atIndex - 1].ToString();

            string domainPart = input[atIndex + 1].ToString();
            string domainPart2 = input[dotIndex - 1].ToString();

            string tldPart = input[dotIndex + 1].ToString();
            string tldPart2 = input[^1].ToString();

            return $"{localPart}************{localPart2}@{domainPart}****{domainPart2}.{tldPart}*{tldPart2}";
        }
    }
}
