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
        public List<ConsumerMAIDDto> MAIDs { get; set; } = new();
        public List<ConsumerTVIDDto> TVIDs { get; set; } = new();
        public List<ConsumerVINDto> VINs { get; set; } = new();
        public ConsumerAgentDto? Agents { get; set; } = null;

        public List<DropRequestCreateDto> DropRequests { get; set; } = new();

        public List<DropRequestReadDto> DropRequestRead { get; set; } = new();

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
        public void AddMAID()
        {
            MAIDs?.Add(new ConsumerMAIDDto());
            AddUnsavedCount();
        }
        public void AddTVID()
        {
            TVIDs?.Add(new ConsumerTVIDDto());
            AddUnsavedCount();
        }
        public void AddVIN()
        {
            VINs?.Add(new ConsumerVINDto());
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
        DEVICEINFO,
        MAID,
        TVID,
        VIN
    }

    public enum ConsumerActivityTypes
    {
        ConsumerLoggedIn,
        ConsumerEligible,
        ViewDropStatus,
        DropRequestCreate,
        DropRequestModify,
        DropRequestAmmend,
        DatabrokerListChange,
        DropRequestCancel,
        DropConfirmationActivity
    }

    public enum ConsumerActivityLogs
    {
        Consumer_logged_in,
        Consumer_eligibility_verified,
        Drop_request_cancelled_by_consumer,
        Consumer_profile_modified,
        Drop_request_created,
        Drop_request_item_removed_from_profile,
        Drop_profile_data_removed_completely,
        Data_broker_selections_updated,
        Drop_request_status_viewed,
        Drop_updates_notification_enrolled,
        Subscribed_to_the_CPPA_newsletter,
        Drop_Confirmation_email_sent,
        Drop_request_feedback_submitted,
        Include_future_data_brokers_updated,
        Drop_request_PDF_downloaded,
        Drop_request_printed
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
            return phone.GetFullPhoneNumber();
        }

        public static string GetFilteredPhoneValue(this ConsumerPhoneDto phone)
        {
            return !string.IsNullOrEmpty(phone.PhoneNumber) && phone.PhoneNumber.Length > 1
            ? $"+{phone.PhoneNumber[0]}********{phone.PhoneNumber[^1]}"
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

    /// <summary>
    /// Extension methods for ConsumerMAIDDto to implement IConsumerField
    /// </summary>
    public static class ConsumerMAIDExtensions
    {
        public static string GetValue(this ConsumerMAIDDto maid)
        {
            return maid.MAID;
        }

        public static string GetFilteredMAIDValue(this ConsumerMAIDDto maid)
        {
            if (string.IsNullOrEmpty(maid.MAID) || maid.MAID.Length <= 1)
                return "";

            int asteriskCount = 18;
            string asterisks = new string('*', asteriskCount);
            return $"{maid.MAID[0]}{asterisks}{maid.MAID[^1]}";
        }

        public static bool IsSaved(this ConsumerMAIDDto maid) => maid.DbId != null;
        public static VerificationStatus IsVerified(this ConsumerMAIDDto maid) => maid.IsVerifiedStatus;
        public static void SetIsVerified(this ConsumerMAIDDto maid, VerificationStatus value) => maid.IsVerifiedStatus = value;
        public static bool ToDelete(this ConsumerMAIDDto maid) => maid.ToDelete;

        public static ConsumerFieldType FieldType(this ConsumerMAIDDto maid) => ConsumerFieldType.MAID;
    }

    /// <summary>
    /// Extension methods for ConsumerTVIDDto to implement IConsumerField
    /// </summary>
    public static class ConsumerTVIDExtensions
    {
        public static string GetValue(this ConsumerTVIDDto tvid)
        {
            return tvid.TVID;
        }

        public static string GetFilteredTVIDValue(this ConsumerTVIDDto tvid)
        {
            if (string.IsNullOrEmpty(tvid.TVID) || tvid.TVID.Length <= 1)
                return "";

            int asteriskCount = 12;
            string asterisks = new string('*', asteriskCount);
            return $"{tvid.TVID[0]}{asterisks}{tvid.TVID[^1]}";
        }

        public static bool IsSaved(this ConsumerTVIDDto tvid) => tvid.DbId != null;
        public static VerificationStatus IsVerified(this ConsumerTVIDDto tvid) => tvid.IsVerifiedStatus;
        public static void SetIsVerified(this ConsumerTVIDDto tvid, VerificationStatus value) => tvid.IsVerifiedStatus = value;
        public static bool ToDelete(this ConsumerTVIDDto tvid) => tvid.ToDelete;

        public static ConsumerFieldType FieldType(this ConsumerTVIDDto tvid) => ConsumerFieldType.TVID;
    }

    /// <summary>
    /// Extension methods for ConsumerVINDto to implement IConsumerField
    /// </summary>
    public static class ConsumerVINExtensions
    {
        public static string GetValue(this ConsumerVINDto vin)
        {
            return vin.VIN;
        }

        public static string GetFilteredVINValue(this ConsumerVINDto vin)
        {
            if (string.IsNullOrEmpty(vin.VIN) || vin.VIN.Length <= 1)
                return "";

            int asteriskCount = 12;
            string asterisks = new string('*', asteriskCount);
            return $"{vin.VIN[0]}{asterisks}{vin.VIN[^1]}";
        }

        public static bool IsSaved(this ConsumerVINDto vin) => vin.DbId != null;
        public static VerificationStatus IsVerified(this ConsumerVINDto vin) => vin.IsVerifiedStatus;
        public static void SetIsVerified(this ConsumerVINDto vin, VerificationStatus value) => vin.IsVerifiedStatus = value;
        public static bool ToDelete(this ConsumerVINDto vin) => vin.ToDelete;

        public static ConsumerFieldType FieldType(this ConsumerVINDto vin) => ConsumerFieldType.VIN;
    }
}
