using Azure;
using Azure.Communication.Email;
using Azure.Communication.Sms;
using Microsoft.Extensions.Configuration;
using System.Text.RegularExpressions;
using CPPA.SharedKernel.Interfaces;
using Azure.Communication;
using Azure.Communication.CallAutomation;

namespace CPPA.Infrastructure.AzureCommunicationServices
{
    public class VerificationService : IVerificationService
    {
        private readonly SmsClient _smsClient;
        private readonly EmailClient _emailClient;
        private readonly CallAutomationClient _callAutomationClient;
        private readonly IConfiguration _configuration;
        private readonly VerificationSessionService _sessionService;
        //  private readonly EventHubProducerClient _eventHubClient;

        public VerificationService(
            IConfiguration configuration,
            VerificationSessionService sessionService)
        {
            _configuration = configuration;
            _sessionService = sessionService;

            string connectionString = _configuration["AzureCommunicationServices:ConnectionString"];
            _smsClient = new SmsClient(connectionString);
            _emailClient = new EmailClient(connectionString);
            _callAutomationClient = new CallAutomationClient(connectionString);

            /**    string eventHubConnectionString = _configuration["EventHubs:ConnectionString"];
                string eventHubName = _configuration["EventHubs:EventHubName"];
                _eventHubClient = new EventHubProducerClient(eventHubConnectionString, eventHubName); **/
        }

        public async Task InitiateVerificationAsync(string userId, string contact, string channel)
        {
            if (channel == "sms" && !IsValidPhoneNumber(contact))
                throw new ArgumentException("Invalid phone number format");
            if (channel == "email" && !IsValidEmail(contact))
                throw new ArgumentException("Invalid email format");
            if (channel == "voice" && !IsValidPhoneNumber(contact))
                throw new ArgumentException("Invalid phone number format");

            string code = GenerateVerificationCode();
            _sessionService.SetVerification(userId, new VerificationData
            {
                Code = code,
                Expiration = DateTime.UtcNow.AddMinutes(10),
                Contact = contact
            });

            if (channel == "sms")
            {
                var fromNumber = _configuration["AzureCommunicationServices:FromPhoneNumber"];
                await _smsClient.SendAsync(from: fromNumber, to: new[] { contact }, message: $"Your verification code is {code}");
            }
            else if (channel == "email")
            {
                var emailRecipients = new EmailRecipients(new[] { new Azure.Communication.Email.EmailAddress(contact) });
                var emailMessage = new EmailMessage(
                    senderAddress: _configuration["AzureCommunicationServices:SenderEmail"],
                    content: new EmailContent("DROP Verification") { PlainText = $"Your code is {code}." },
                    recipients: emailRecipients);
                await _emailClient.SendAsync(wait: WaitUntil.Completed, message: emailMessage);
            }
            else if (channel == "voice")
            {
                var fromNumber = _configuration["AzureCommunicationServices:FromPhoneNumber"];
                var source = new PhoneNumberIdentifier(fromNumber);
                var target = new PhoneNumberIdentifier(contact);
                var callInvite = new CallInvite(target, source);

                try
                {
                    // Create call options with a valid HTTPS callback URI and Cognitive Services endpoint
                    var callbackUri = _configuration["AzureCommunicationServices:CallbackUri"];
                    var cognitiveServicesEndpoint = _configuration["AzureCommunicationServices:CognitiveServicesEndpoint"];
                    var createCallOptions = new CreateCallOptions(callInvite, new Uri(callbackUri))
                    {
                        CallIntelligenceOptions = new CallIntelligenceOptions
                        {
                            CognitiveServicesEndpoint = new Uri(cognitiveServicesEndpoint)
                        }
                    };
                    var createCallResult = await _callAutomationClient.CreateCallAsync(createCallOptions);

                    var callConnection = createCallResult.Value.CallConnection;
                    bool isEstablished = false;
                    int maxAttempts = 10;
                    int attempt = 0;
                    while (attempt < maxAttempts && !isEstablished)
                    {
                        var callProperties = await callConnection.GetCallConnectionPropertiesAsync();
                        Console.WriteLine($"Call state after attempt {attempt + 1}: {callProperties.Value.CallConnectionState}");
                        if (callProperties.Value.CallConnectionState == CallConnectionState.Connected)
                        {
                            isEstablished = true;
                        }
                        else
                        {
                            await Task.Delay(2000);
                            attempt++;
                        }
                    }

                    if (!isEstablished)
                    {
                        Console.WriteLine($"Call failed to establish for user {userId} at {DateTime.UtcNow}");
                        await callConnection.HangUpAsync(forEveryone: true);
                        throw new InvalidOperationException("Failed to establish call within timeout period.");
                    }

                    Console.WriteLine($"Call established for user {userId} at {DateTime.UtcNow}");

                    code = string.Join(". ", code.ToCharArray());

                    var ttsMessage = $"Please listen carefully. Your verification code is {code}. Please enter this code to verify your phone number.";
                    var textSource = new TextSource(ttsMessage)
                    {
                        VoiceName = "en-US-JennyNeural"
                    };

                    try
                    {
                        Console.WriteLine($"Playing TTS message for user {userId} at {DateTime.UtcNow}");
                        maxAttempts = 3;
                        attempt = 0;
                        while (attempt < maxAttempts)
                        {
                            attempt++;
                            await callConnection.GetCallMedia().PlayToAllAsync(textSource);
                            Console.WriteLine($"TTS message played successfully for user {userId} at {DateTime.UtcNow}");
                            await Task.Delay(7000);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Failed to play TTS message for user {userId}: {ex.Message} at {DateTime.UtcNow}");
                        throw new InvalidOperationException($"Failed to play TTS message: {ex.Message}", ex);
                    }

                    var finalCallProperties = await callConnection.GetCallConnectionPropertiesAsync();
                    Console.WriteLine($"Call state before hang-up: {finalCallProperties.Value.CallConnectionState} at {DateTime.UtcNow}");

                    await callConnection.HangUpAsync(forEveryone: true);
                    Console.WriteLine($"Call hung up for user {userId} at {DateTime.UtcNow}");
                }
                catch (RequestFailedException ex)
                {
                    Console.WriteLine($"Call failed for user {userId}: {ex.Message} (Status: {ex.Status}, ErrorCode: {ex.ErrorCode}) at {DateTime.UtcNow}");
                    throw new InvalidOperationException($"Failed to initiate voice verification: {ex.Message} (Status: {ex.Status}, ErrorCode: {ex.ErrorCode})", ex);
                }
            }

            string logMessage = $"VerificationInitiated|{userId}|Code sent to {contact} via {channel}|{DateTime.UtcNow}";
            // using EventDataBatch eventBatch = await _eventHubClient.CreateBatchAsync();
            // eventBatch.TryAdd(new EventData(Encoding.UTF8.GetBytes(logMessage)));
            //   await _eventHubClient.SendAsync(eventBatch);
        }

        public async Task<bool> VerifyCodeAsync(string userId, string contact, string code, string channel)
        {
            var verificationData = _sessionService.GetVerification(userId);
            if (verificationData == null)
                throw new InvalidOperationException("Verification not found");

            if (verificationData.Expiration < DateTime.UtcNow)
            {
                _sessionService.ClearVerification(userId);
                throw new InvalidOperationException("Verification code expired");
            }

            if (verificationData.Code != code || verificationData.Contact != contact)
                throw new InvalidOperationException("Invalid verification code or contact");

            // Log success without hashing
            string logMessage = $"VerificationCompleted|{userId}|{channel} verified|{DateTime.UtcNow}";
            //   using EventDataBatch eventBatch = await _eventHubClient.CreateBatchAsync();
            //   eventBatch.TryAdd(new EventData(Encoding.UTF8.GetBytes(logMessage)));
            //   await _eventHubClient.SendAsync(eventBatch);

            _sessionService.ClearVerification(userId);
            return true;
        }

        public async Task ResendVerificationAsync(string userId, string contact, string channel)
        {
            await InitiateVerificationAsync(userId, contact, channel);
        }
        public async Task SendConfirmationEmailAsync(string userId, string email, string message)
        {
            if (!IsValidEmail(email))
                throw new ArgumentException("Invalid email format");

            var emailRecipients = new EmailRecipients(new[] { new Azure.Communication.Email.EmailAddress(email) });
            var emailMessage = new EmailMessage(
                senderAddress: _configuration["AzureCommunicationServices:SenderEmail"],
                content: new EmailContent("DROP Request Confirmation") { PlainText = message },
                recipients: emailRecipients);

            await _emailClient.SendAsync(wait: WaitUntil.Completed, message: emailMessage);

            string logMessage = $"ConfirmationEmailSent|{userId}|Email sent to {email}|{DateTime.UtcNow}";

        }
        private bool IsValidPhoneNumber(string phoneNumber) => Regex.IsMatch(phoneNumber, @"^\+1\d{10}$");
        private bool IsValidEmail(string email) => Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        private string GenerateVerificationCode() => new Random().Next(100000, 999999).ToString();


    }
}