using CPPA.SharedKernel.DTOs.Consumers;

namespace CPPA.SharedKernel.Security
{
    public static class ConsumerCreateDtoHash
    {
        public delegate string HashFunction(string input);

        public static void HashNames(ConsumerCreateDto consumerCreateDto, HashFunction hashFunction)
        {
            foreach (var name in consumerCreateDto.Names)
            {
                name.FirstName = hashFunction(name.FirstName);
                name.MiddleName = hashFunction(name.MiddleName);
                name.LastName = hashFunction(name.LastName);
            }
        }

        public static void HashZipCodes(ConsumerCreateDto consumerCreateDto, HashFunction hashFunction)
        {
            foreach (var zipCode in consumerCreateDto.ZipCodes)
            {
                zipCode.ZipCode = hashFunction(zipCode.ZipCode);
            }
        }

        public static void HashEmails(ConsumerCreateDto consumerCreateDto, HashFunction hashFunction)
        {
            foreach (var email in consumerCreateDto.Emails)
            {
                email.Email = hashFunction(email.Email);
            }
        }

        public static void HashPhones(ConsumerCreateDto consumerCreateDto, HashFunction hashFunction)
        {
            foreach (var phone in consumerCreateDto.Phones)
            {
                phone.PhoneNumber = hashFunction(phone.PhoneNumber);
            }
        }

        public static void HashDevices(ConsumerCreateDto consumerCreateDto, HashFunction hashFunction)
        {
            foreach (var device in consumerCreateDto.Devices)
            {
                device.DeviceIdentifier = hashFunction(device.DeviceIdentifier);
            }
        }

        public static void HashAllFields(ConsumerCreateDto consumerCreateDto, HashFunction hashFunction)
        {
            HashNames(consumerCreateDto, hashFunction);
            consumerCreateDto.DateOfBirth = hashFunction(consumerCreateDto.DateOfBirth);
            HashZipCodes(consumerCreateDto, hashFunction);
            HashEmails(consumerCreateDto, hashFunction);
            HashPhones(consumerCreateDto, hashFunction);
            HashDevices(consumerCreateDto, hashFunction);
        }
        public static void HashNames(ConsumerReadDto consumerReadDto, HashFunction hashFunction)
        {
            foreach (var name in consumerReadDto.Names)
            {
                if (!string.IsNullOrWhiteSpace(name.FirstName))
                    name.FirstName = hashFunction(name.FirstName);
                if (!string.IsNullOrWhiteSpace(name.MiddleName))
                    name.MiddleName = hashFunction(name.MiddleName);
                if (!string.IsNullOrWhiteSpace(name.LastName))
                    name.LastName = hashFunction(name.LastName);
                if (!string.IsNullOrWhiteSpace(name.Suffix))
                    name.Suffix = hashFunction(name.Suffix);
            }
        }

        public static void HashZipCodes(ConsumerReadDto consumerReadDto, HashFunction hashFunction)
        {
            foreach (var zipCode in consumerReadDto.ZipCodes)
            {
                if (!string.IsNullOrWhiteSpace(zipCode.ZipCode))
                    zipCode.ZipCode = hashFunction(zipCode.ZipCode);
            }
        }

        public static void HashEmails(ConsumerReadDto consumerReadDto, HashFunction hashFunction)
        {
            foreach (var email in consumerReadDto.Emails)
            {
                if (!string.IsNullOrWhiteSpace(email.Email))
                    email.Email = hashFunction(email.Email);
            }
        }

        public static void HashPhones(ConsumerReadDto consumerReadDto, HashFunction hashFunction)
        {
            foreach (var phone in consumerReadDto.Phones)
            {
                if (!string.IsNullOrWhiteSpace(phone.PhoneNumber))
                    phone.PhoneNumber = hashFunction(phone.PhoneNumber);
            }
        }

        public static void HashDevices(ConsumerReadDto consumerReadDto, HashFunction hashFunction)
        {
            foreach (var device in consumerReadDto.Devices)
            {
                if (!string.IsNullOrWhiteSpace(device.DeviceIdentifier))
                    device.DeviceIdentifier = hashFunction(device.DeviceIdentifier);
            }
        }

        public static void HashAllFields(ConsumerReadDto consumerReadDto, HashFunction hashFunction)
        {
            HashNames(consumerReadDto, hashFunction);
            HashZipCodes(consumerReadDto, hashFunction);
            HashEmails(consumerReadDto, hashFunction);
            HashPhones(consumerReadDto, hashFunction);
            HashDevices(consumerReadDto, hashFunction);
        }
    }
}
