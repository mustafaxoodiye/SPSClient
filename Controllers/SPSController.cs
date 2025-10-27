using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SPSClient.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SPSController : ControllerBase
    {

        private readonly SPSService _spsService;

        public SPSController(SPSService spsService)
        {
            _spsService = spsService;
        }

        [HttpPost("VerifyAccount")]
        public async Task<IActionResult> VerifyPayeeAccountAsync(PayeeVerificationRequest request)
        {
            var result = await _spsService.VerifyPayeeAccountAsync(request);
            return Ok(result);
        }

        [HttpPost("TransferFunds")]
        public async Task<ActionResult> TransferFunds(TransferFundsRequest request)
        {
            var result = await _spsService.TransferFunds(request);
            return Ok(result);
        }
    }
}

public class PayeeVerificationRequest
{
    [RequiredIfNull(nameof(AccountNo), ErrorMessage = "Code cannot be empty.")]
    public string? Code { get; set; }

    [RequiredIfNull(nameof(Code), ErrorMessage = "Account number cannot be empty.")]
    public string? AccountNo { get; set; }

    [RequiredIfNull(nameof(Code), ErrorMessage = "Account Type cannot be empty.")]
    public string? AccountType { get; set; }

    [RequiredIfNull(nameof(Code), ErrorMessage = "Currency cannot be empty.")]
    public string? Currency { get; set; }

    [RequiredIfNull(nameof(Code), ErrorMessage = "Agent cannot be empty.")]
    public string? Agent { get; set; }
}

public class PayeeVerificationResponse
{
    public string OriginatorId { get; set; }

    public bool Verified { get; set; }

    public string Reason { get; set; }

    public string PayeeName { get; set; }

    public string OriginalAccount { get; set; }

    public string ProvidedAccount { get; set; }

    public string MsgId { get; set; }

    public string BIC { get; set; }
}

public class RequiredIfNullAttribute : ValidationAttribute
{
    private readonly string _dependentProperty;

    public RequiredIfNullAttribute(string dependentProperty)
    {
        _dependentProperty = dependentProperty;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var dependentProperty = validationContext.ObjectType.GetProperty(_dependentProperty);
        if (dependentProperty == null)
            return new ValidationResult($"Unknown property: {_dependentProperty}");

        var dependentValue = dependentProperty.GetValue(validationContext.ObjectInstance);
        if (dependentValue == null && value == null)
            return new ValidationResult(ErrorMessage);

        return ValidationResult.Success;
    }
}

public class TransferFundsRequest
{
    [Required]
    public string SourceOfFund { get; set; }

    [Required]
    public string Creditor { get; set; }

    [Required]
    public string CreditorAccount { get; set; }

    [Required]
    public string CreditorAccountType { get; set; }

    [Required]
    public string CreditorAddress { get; set; }

    [Required]
    public string Currency { get; set; }

    [Required]
    public string Agent { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
    public decimal Amount { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Charge must be zero or positive")]
    public decimal Charge { get; set; }

    [Required]
    public string Narration { get; set; }

    [Required]
    public string MsgId { get; set; }

    public CategoryPurpose Category { get; set; } = CategoryPurpose.C2CCRT;

    public LocalInstrument Instrument { get; set; } = LocalInstrument.P2P;
}

public enum CategoryPurpose
{
    C2CCRT,
    C2BSQR
}

public enum LocalInstrument
{
    P2P,
    P2M
}

public sealed class TransferFundsResponse
{
    public string Id { get; set; }

    public TransactionStatus Status { get; set; }

    public string Message { get; set; }

    public string AdditionalInfo { get; set; }
}

public enum TransactionStatus
{
    PMD,

    RJCT,

    ACSC,

    RTN
}