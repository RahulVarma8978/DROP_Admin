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

        public static void HashMAIDs(ConsumerCreateDto consumerCreateDto, HashFunction hashFunction)
        {
            foreach (var maid in consumerCreateDto.MAIDs)
            {
                maid.MAID = hashFunction(maid.MAID);
            }
        }

        public static void HashVINs(ConsumerCreateDto consumerCreateDto, HashFunction hashFunction)
        {
            foreach (var vin in consumerCreateDto.VINs)
            {
                vin.VIN = hashFunction(vin.VIN);
            }
        }

        public static void HashTVIDs(ConsumerCreateDto consumerCreateDto, HashFunction hashFunction)
        {
            foreach (var tvid in consumerCreateDto.TVIDs)
            {
                tvid.TVID = hashFunction(tvid.TVID);
            }
        }

        public static void HashAllFields(ConsumerCreateDto consumerCreateDto, HashFunction hashFunction)
        {
            HashNames(consumerCreateDto, hashFunction);
            consumerCreateDto.DateOfBirth = hashFunction(consumerCreateDto.DateOfBirth);
            HashZipCodes(consumerCreateDto, hashFunction);
            HashEmails(consumerCreateDto, hashFunction);
            HashPhones(consumerCreateDto, hashFunction);
            HashMAIDs(consumerCreateDto, hashFunction);
            HashVINs(consumerCreateDto, hashFunction);
            HashTVIDs(consumerCreateDto, hashFunction);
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

        public static void HashMAIDs(ConsumerReadDto consumerReadDto, HashFunction hashFunction)
        {
            foreach (var maid in consumerReadDto.MAIDs)
            {
                if (!string.IsNullOrWhiteSpace(maid.MAID))
                    maid.MAID = hashFunction(maid.MAID);
            }
        }

        public static void HashVINs(ConsumerReadDto consumerReadDto, HashFunction hashFunction)
        {
            foreach (var vin in consumerReadDto.VINs)
            {
                if (!string.IsNullOrWhiteSpace(vin.VIN))
                    vin.VIN = hashFunction(vin.VIN);
            }
        }

        public static void HashTVIDs(ConsumerReadDto consumerReadDto, HashFunction hashFunction)
        {
            foreach (var tvid in consumerReadDto.TVIDs)
            {
                if (!string.IsNullOrWhiteSpace(tvid.TVID))
                    tvid.TVID = hashFunction(tvid.TVID);
            }
        }

        public static void HashAllFields(ConsumerReadDto consumerReadDto, HashFunction hashFunction)
        {
            HashNames(consumerReadDto, hashFunction);
            HashZipCodes(consumerReadDto, hashFunction);
            HashEmails(consumerReadDto, hashFunction);
            HashPhones(consumerReadDto, hashFunction);
            HashMAIDs(consumerReadDto, hashFunction);
            HashVINs(consumerReadDto, hashFunction);
            HashTVIDs(consumerReadDto, hashFunction);
        }
    }
}