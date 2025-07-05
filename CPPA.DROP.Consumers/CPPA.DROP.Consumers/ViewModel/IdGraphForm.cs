using CPPA.DROP.Consumers.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CPPA.DROP.Consumers.ViewModel
{
    public class IDGraphForm
    {
        //public Guid ConsumerGuid { get; set; }

        public int UnsavedCount { get; set; } = 0;

        public List<IDGName> Names { get; set; } = new();

        public List<IDGDate> DateOfBirths { get; set; } = new();

        public List<IDGZipCode> ZipCodes { get; set; } = new();

        public List<IDGEmail> EmailAddresses { get; set; } = new();

        public List<IDGPhone> PhoneNumbers { get; set; } = new();

        public List<IDGDeviceInfo> DeviceIdentifiers { get; set; } = new();

        public bool AuthorizedAgent { get; set; } = false;

        public void AddName()
        {
            Names?.Add(new IDGName());
            AddUnsavedCount();
        }

        public void AddDateOfBirth()
        {
            DateOfBirths?.Add(new IDGDate());
            AddUnsavedCount();
        }

        public void AddZipCode()
        {
            ZipCodes?.Add(new IDGZipCode());
            AddUnsavedCount();
        }

        public void AddEmailAddress()
        {
            EmailAddresses?.Add(new IDGEmail());
            AddUnsavedCount();
        }

        public void AddPhoneNumber()
        {
            PhoneNumbers?.Add(new IDGPhone());
            AddUnsavedCount();
        }

        public void AddDeviceIdentifier()
        {
            DeviceIdentifiers?.Add(new IDGDeviceInfo());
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

        public void MarkFieldAsSaved(IDGField field)
        {
            field.isSaved = true;
            RemoveUnsavedCount();
        }

        public void DeleteFieldFromCollection<T>(List<T> collection, int index) where T : IDGField
        {
            if (index < 0 || index >= collection.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "Index is out of range.");
            }
            var field = collection[index];
            if (field != null)
            {
                if (field.DbId != null)
                {
                    field.ToDelete = true;
                }
                else
                {
                    collection.Remove(field);
                    RemoveUnsavedCount();
                }
            }
        }
    }

    public enum VerificationStatus
    {
        UNVERIFIED,
        VERIFYING,
        VERIFIED
    }

    public enum IDGFieldType
    {
        NAME,
        DOB,
        ZIPCODE,
        EMAIL,
        PHONE,
        DEVICEINFO
    }

    /// <summary>
    /// Represents a generic string field with a single string value.
    /// Needed to make a class that encapsulated the string primitive type for compatibility with "bind-value:" within the IDGraph form.
    /// </summary>
    public class IDGField
    {
        /// <summary>
        /// Gets or sets the string value of the field.
        /// </summary>
        public string Value { get; set; } = string.Empty;

        public bool isSaved { get; set; } = false;

        public VerificationStatus isVerified { get; set; } = VerificationStatus.UNVERIFIED;  // Added to track if the phone number or email is verified

        // DbId refers to the column Id if this field was retrieved from a db context
        // Deleting a field with a DbId should mark it for deletion
        public int? DbId { get; set; }

        public bool ToDelete { get; set; } = false; // Added to mark the field for deletion

        public IDGFieldType FieldType { get; set; }

        public IDGField(IDGFieldType type)
        {
            FieldType = type;
        }
    }

    /// <summary>
    /// Represents a person's name.
    /// </summary>
    public class IDGName : IDGField
    {
        public string LastName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string? MiddleName { get; set; }
        public string? Suffix { get; set; }

        public string Name => $"{FirstName} {LastName}";

        public string FilteredName =>
            (FirstName.Length > 0 && LastName.Length > 0)
                ? $"{FirstName[0]}***{LastName[^1]}"
                : "**";

        public IDGName() : base(IDGFieldType.NAME) { }
    }

    public class IDGDate : IDGField
    {
        public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Now);

        public string FilteredDate =>
            Value.Length > 0 ? $"*//*{Value[^1]}" : "//**";

        public IDGDate() : base(IDGFieldType.DOB) { }
    }

    /// <summary>
    /// Represents a zip code field.
    /// </summary>
    public class IDGZipCode : IDGField
    {
        public string FilteredZipCode =>
            Value.Length > 0 ? $"{Value[0]}*{Value[^1]}" : "**";

        public IDGZipCode() : base(IDGFieldType.ZIPCODE) { }
    }

    /// <summary>
    /// Represents an email address field.
    /// </summary>
    public class IDGEmail : IDGField
    {
        public bool isDuplicate { get; set; } = false;

        public string FilteredEmail =>
            Value.Length > 0 && isSaved ? HashFilterService.ComputeEmailFilter(Value) : "*";

        public IDGEmail() : base(IDGFieldType.EMAIL) { }
    }

    /// <summary>
    /// Represents a phone number field.
    /// </summary>
    public class IDGPhone : IDGField
    {
        public bool isDuplicate { get; set; } = false;

        public string AreaCode =>
            Value.Length >= 3 ? Value.Substring(0, 3) : string.Empty;

        public string FilteredPhone =>
            Value.Length > 0 ? $"{Value[0]}***{Value[^1]}" : "";

        public IDGPhone() : base(IDGFieldType.PHONE) { }
    }

    /// <summary>
    /// Represents a device identifier field.
    /// </summary>
    public class IDGDeviceInfo : IDGField
    {
        public string FilteredDeviceInfo =>
            Value.Length > 0 ? $"{Value[0]}****{Value[^1]}" : "*";

        public IDGDeviceInfo() : base(IDGFieldType.DEVICEINFO) { }
    }
}