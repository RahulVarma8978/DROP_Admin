using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using CPPA.SharedKernel.DTOs.Security;

namespace CPPA.SharedKernel.DTOs.Consumers
{
   
    public class ConsumerIdentityFormDto
    {
        public Guid ConsumerGuid { get; set; }

        public int UnsavedCount { get; set; } = 0;

        public List<ConsumerNameDto> Names { get; set; } = new();

        public string DateOfBirth { get; set; }

        public string? ConfirmationEmail { get; set; }

        public List<ConsumerZipCodeDto> ZipCodes { get; set; } = new();

        public List<ConsumerEmailDto> EmailAddresses { get; set; } = new();

        public List<ConsumerPhoneDto> PhoneNumbers { get; set; } = new();

        public List<ConsumerDeviceDto> DeviceIdentifiers { get; set; } = new();

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public ConsumerAgentDto? Agents { get; set; } = null;

        public List<DropRequestCreateDto> DropRequests { get; set; } = new();

        public bool AuthorizedAgent { get; set; } = false;

        public void AddName()
        {
            Names?.Add(new ConsumerNameDto());
            AddUnsavedCount();
        }

        public void AddZipCode()
        {
            ZipCodes?.Add(new ConsumerZipCodeDto());
            AddUnsavedCount();
        }

        public void AddEmailAddress()
        {
            EmailAddresses?.Add(new ConsumerEmailDto());
            AddUnsavedCount();
        }

        public void AddPhoneNumber()
        {
            PhoneNumbers?.Add(new ConsumerPhoneDto());
            AddUnsavedCount();
        }

        public void AddDeviceIdentifier()
        {
            DeviceIdentifiers?.Add(new ConsumerDeviceDto());
            AddUnsavedCount();
        }

        public void AddUnsavedCount()
        {
            UnsavedCount++;
        }

        public void RemoveUnsavedCount()
        {
            UnsavedCount--;
        }

        public void MarkFieldAsSaved(object field)
        {
            
            RemoveUnsavedCount();
        }

        public void DeleteFieldFromCollection<T>(List<T> collection, int index) where T : class
        {
            if (index < 0 || index >= collection.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "Index is out of range.");
            }
            var field = collection[index];
            if (field != null)
            {
                collection.Remove(field);
                RemoveUnsavedCount();
            }
        }

    }

    public enum VerificationStatus
    {
        UNVERIFIED,
        VERIFYING,
        VERIFIED
    }

    public enum ConsumerFieldType
    {
        NAME,
        DOB,
        ZIPCODE,
        EMAIL,
        PHONE,
        DEVICEINFO
    }

    /// <summary>
    /// Interface for consumer fields to provide common functionality
    /// </summary>
    public interface IConsumerField
    {
        bool IsSaved { get; set; }
        VerificationStatus IsVerified { get; set; }
        bool ToDelete { get; set; }
        ConsumerFieldType FieldType { get; set; }
        string GetValue();
        string GetFilteredValue();
    }

    /// <summary>
    /// Base class for consumer fields with common functionality
    /// </summary>
    public abstract class ConsumerFieldBase : IConsumerField
    {
        public bool IsSaved { get; set; } = false;
        public VerificationStatus IsVerified { get; set; } = VerificationStatus.UNVERIFIED;
        public bool ToDelete { get; set; } = false;
        public ConsumerFieldType FieldType { get; set; }

        protected ConsumerFieldBase(ConsumerFieldType type)
        {
            FieldType = type;
        }

        public abstract string GetValue();
        public abstract string GetFilteredValue();
    }

    /// <summary>
    /// Extension methods for ConsumerNameDto to implement IConsumerField
    /// </summary>
    public static class ConsumerNameExtensions
    {
        public static string GetValue(this ConsumerNameDto name)
        {
            return $"{name.FirstName} {name.LastName}".Trim();
        }

        public static string GetFilteredNameValue(this ConsumerNameDto name)
        {
            if (string.IsNullOrEmpty(name.FirstName) || string.IsNullOrEmpty(name.LastName))
                return "***";

            return (name.FirstName.Length > 0 && name.LastName.Length > 0) ? $"{name.FirstName[0]}**************{name.LastName[^1]}" : "***";
        }

        public static bool IsSaved(this ConsumerNameDto name) => name.DbId != null;

        public static VerificationStatus IsVerified(this ConsumerNameDto name) => name.IsVerifiedStatus;
        public static void SetIsVerified(this ConsumerNameDto name, VerificationStatus value) => name.IsVerifiedStatus = value;

        public static bool ToDelete(this ConsumerNameDto name) => false;

        public static ConsumerFieldType FieldType(this ConsumerNameDto name) => ConsumerFieldType.NAME;
    }

    /// <summary>
    /// Extension methods for ConsumerEmailDto to implement IConsumerField
    /// </summary>
    public static class ConsumerEmailExtensions
    {
        public static string GetValue(this ConsumerEmailDto email)
        {
            return email.Email;
        }

        public static string GetFilteredEmailValue(this ConsumerEmailDto email)
        {
            return !string.IsNullOrEmpty(email.Email) ? HashFilterService.ComputeEmailFilter(email.Email) : "*";
        }

        public static bool IsSaved(this ConsumerEmailDto email) => false;

        public static VerificationStatus IsVerified(this ConsumerEmailDto email) => email.IsVerifiedStatus;

        public static void SetIsVerified(this ConsumerEmailDto email, VerificationStatus value) => email.IsVerifiedStatus = value;

        public static bool ToDelete(this ConsumerEmailDto email) => false;

        public static ConsumerFieldType FieldType(this ConsumerEmailDto email) => ConsumerFieldType.EMAIL;
    }

    /// <summary>
    /// Extension methods for ConsumerPhoneDto to implement IConsumerField
    /// </summary>
    public static class ConsumerPhoneExtensions
    {
        public static string GetValue(this ConsumerPhoneDto phone)
        {
            return phone.PhoneNumber;
        }

        public static string GetFilteredPhoneValue(this ConsumerPhoneDto phone)
        {
            return !string.IsNullOrEmpty(phone.PhoneNumber) && phone.PhoneNumber.Length > 1
            ? $"{phone.PhoneNumber[0]}********{phone.PhoneNumber[^1]}"
            : "*";

        }

        public static string GetAreaCode(this ConsumerPhoneDto phone)
        {
            return phone.PhoneNumber.Length >= 3 ? phone.PhoneNumber.Substring(0, 3) : string.Empty;
        }
        public static bool IsSaved(this ConsumerPhoneDto phone) => phone.DbId != null;
        public static VerificationStatus IsVerified(this ConsumerPhoneDto phone) => phone.IsVerifiedStatus;
        public static void SetIsVerified(this ConsumerPhoneDto phone, VerificationStatus value) => phone.IsVerifiedStatus = value;
        public static bool ToDelete(this ConsumerPhoneDto phone) => false;

        public static ConsumerFieldType FieldType(this ConsumerPhoneDto phone) => ConsumerFieldType.PHONE;
    }

    /// <summary>
    /// Extension methods for ConsumerZipCodeDto to implement IConsumerField
    /// </summary>
    public static class ConsumerZipCodeExtensions
    {
        public static string GetValue(this ConsumerZipCodeDto zipCode)
        {
            return zipCode.ZipCode;
        }

        public static string GetFilteredZipCodeValue(this ConsumerZipCodeDto zipCode)
        {
            return !string.IsNullOrEmpty(zipCode.ZipCode) && zipCode.ZipCode.Length > 1
            ? $"{zipCode.ZipCode[0]}***{zipCode.ZipCode[^1]}"
            : "**";

        }

        public static bool IsSaved(this ConsumerZipCodeDto zipCode) => zipCode.DbId != null;

        public static VerificationStatus IsVerified(this ConsumerZipCodeDto zipCode) => zipCode.IsVerifiedStatus;
        public static void SetIsVerified(this ConsumerZipCodeDto zipCode, VerificationStatus value) => zipCode.IsVerifiedStatus = value;
        public static bool ToDelete(this ConsumerZipCodeDto zipCode) => false;

        public static ConsumerFieldType FieldType(this ConsumerZipCodeDto zipCode) => ConsumerFieldType.ZIPCODE;
    }

    /// <summary>
    /// Extension methods for ConsumerDeviceDto to implement IConsumerField
    /// </summary>
    public static class ConsumerDeviceExtensions
    {
        public static string GetValue(this ConsumerDeviceDto device)
        {
            return device.DeviceIdentifier;
        }

        public static string GetFilteredDeviceValue(this ConsumerDeviceDto device)
        {
            if (string.IsNullOrEmpty(device.DeviceIdentifier) || device.DeviceIdentifier.Length <= 1)
                return "";

            // Define category GUIDs
            var maidGuid = new Guid("1C1BD32C-C6E6-47B2-9E45-5554A83121CC");
            var tvidGuid = new Guid("9DE656E7-C8D6-4852-B7C6-77CCC176167F");
            var vinGuid = new Guid("2C5DF40C-A20B-4B37-9F79-BEE619727F51");

            // Determine number of asterisks based on category
            int asteriskCount;
            if (device.CategoryId == maidGuid)
            {
                asteriskCount = 18; // MAID gets 18 asterisks
            }
            else
            {
                asteriskCount = 12; // Default fallback
            }

            string asterisks = new string('*', asteriskCount);
            return $"{device.DeviceIdentifier[0]}{asterisks}{device.DeviceIdentifier[^1]}";
        }

        public static bool IsSaved(this ConsumerDeviceDto device) => device.DbId != null;
        public static VerificationStatus IsVerified(this ConsumerDeviceDto device) => device.IsVerifiedStatus;
        public static void SetIsVerified(this ConsumerDeviceDto device, VerificationStatus value) => device.IsVerifiedStatus = value;
        public static bool ToDelete(this ConsumerDeviceDto device) => false;

        public static ConsumerFieldType FieldType(this ConsumerDeviceDto device) => ConsumerFieldType.DEVICEINFO;
    }
    public static class DateOfBirthExtensions
    {
        public static string GetFilteredDateValue(this string dateOfBirth)
        {
            if (string.IsNullOrEmpty(dateOfBirth))
                return "//*";

            if (IsHashedValue(dateOfBirth))
            {
                var (firstDigit, lastDigit) = ExtractFirstAndLastDigitFromHash(dateOfBirth);
                return $"{firstDigit}*/**/***{lastDigit}";
            }

            return "//*";
        }

        private static bool IsHashedValue(string value)
        {
            if (string.IsNullOrEmpty(value) || value.Length <= 20)
                return false;


            if (value.Contains('=') || value.Contains('+') || value.Contains('/'))
            {
                return true;
            }


            bool hasDateSeparators = value.Contains('/') || value.Contains('-') || value.Contains(' ');
            if (!hasDateSeparators && value.Length > 15)
            {
                return true;
            }

            return false;
        }

        private static (string firstDigit, string lastDigit) ExtractFirstAndLastDigitFromHash(string hashedValue)
        {
            string firstDigit = "*";
            string lastDigit = "*";

            // Find first digit
            for (int i = 0; i < hashedValue.Length; i++)
            {
                if (char.IsDigit(hashedValue[i]))
                {
                    firstDigit = hashedValue[i].ToString();
                    break;
                }
            }

            // Find last digit
            int lastEqualsIndex = hashedValue.LastIndexOf('=');
            if (lastEqualsIndex >= 0 && lastEqualsIndex < hashedValue.Length - 1)
            {
                string afterEquals = hashedValue.Substring(lastEqualsIndex + 1);
                if (afterEquals.Length > 0 && char.IsDigit(afterEquals[0]))
                {
                    lastDigit = afterEquals[0].ToString();
                    return (firstDigit, lastDigit);
                }
            }

            for (int i = hashedValue.Length - 1; i >= 0; i--)
            {
                if (char.IsDigit(hashedValue[i]))
                {
                    lastDigit = hashedValue[i].ToString();
                    break;
                }
            }

            return (firstDigit, lastDigit);
        }
    }
}