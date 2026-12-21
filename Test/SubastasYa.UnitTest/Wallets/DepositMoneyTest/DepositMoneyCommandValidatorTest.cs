using Application.Features.Wallets.Commands;
using Application.Features.Wallets.Validators;
using FluentValidation.TestHelper;
namespace SubastasYa.UnitTest.Wallets.DepositMoneyTest
{
    public class DepositMoneyCommandValidatorTest
    {
        private readonly DepositMoneyCommandValidator _validator;
        public DepositMoneyCommandValidatorTest()
        {
            _validator = new DepositMoneyCommandValidator();
        }
        [Fact]
        public void AmountPositive_ShouldNotHaveValidationError()
        {
            var _command = new DepositMoneyCommand(100);
            var testResult = _validator.TestValidate(_command);

            testResult.ShouldNotHaveValidationErrorFor(x=>x.Amount);
        }
        [Theory]
        [InlineData(0)]
        [InlineData(-100)]
        public void AmountZeroOrNegative_ShouldHaveError(decimal Amount)
        {
            var _command = new DepositMoneyCommand(Amount);
            var testResult = _validator.TestValidate(_command);
            
            testResult.ShouldHaveValidationErrorFor(x=> x.Amount)
            .WithErrorMessage("El monto debe ser mayor a cero.");
        }
        [Fact]
        public void AmountPositiveDecimal_ShouldNotHaveValidationError()
        {
            var _command = new DepositMoneyCommand(0.50m);
            var testResult = _validator.TestValidate(_command);
        
            testResult.ShouldNotHaveValidationErrorFor(x=> x.Amount);
        }
    }
}