using Application.Features.Auctions.Commands;
using Application.Features.Auctions.Validators;
using FluentValidation.TestHelper;


namespace SubastasYa.UnitTest.Auctions.CreateAuctionTest
{
    public class CreateAuctionCommandValidatorTest
    {
        private readonly CreateAuctionCommandValidator _validator;
        public CreateAuctionCommandValidatorTest()
        {
            _validator = new CreateAuctionCommandValidator();
        }
        private CreateAuctionCommand CreateValidCommand()
        {
            var now = DateTime.UtcNow;

            return new CreateAuctionCommand(
                Title: "Subasta de prueba",
                Description: "Subasta creada para los test",
                BasePrice: 1000m,
                MinimumIncrement: 100m,
                StartDate: now.AddHours(1),
                FinishDate: now.AddHours(12),
                CategoryId: 1,
                image: new MemoryStream(new byte[] { 1, 2, 3 }),
                filename: "image.jpg",
                contentType: "image/jpg"
                );
        }
        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        public void Validate_TitleEmpty_ShouldHaveError(string? title)
        {
            var command = CreateValidCommand() with { Title= title!};
            using (command.image)
            {
                var result = _validator.TestValidate(command);
                result.ShouldHaveValidationErrorFor(x => x.Title);
            }     
        }
        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        public void Validate_DescriptionEmpty_ShouldHaveError(string? description)
        {
            var command = CreateValidCommand() with { Description= description! };
            using (command.image)
            {
                var result = _validator.TestValidate(command);
                result.ShouldHaveValidationErrorFor(x => x.Description);
            }
            
        }
        [Fact]
        public void Validate_BasePriceZero_ShouldHaveError()
        {
            var command = CreateValidCommand() with { BasePrice=0m };
            using (command.image)
            {
                var result = _validator.TestValidate(command);
                result.ShouldHaveValidationErrorFor(x => x.BasePrice);
            } 
        }
        [Fact]
        public void Validate_MinimumIncrementZero_ShouldHaveError()
        {
            var command = CreateValidCommand() with { MinimumIncrement=0m };
            using (command.image)
            {
                var result = _validator.TestValidate(command);
                result.ShouldHaveValidationErrorFor(x => x.MinimumIncrement);
            }
        }
        [Fact]
        public void Validate_CategoryIdZero_ShouldHaveError()
        {
            var command = CreateValidCommand() with {CategoryId =0};
            using (command.image)
            {
                var result = _validator.TestValidate(command);
                result.ShouldHaveValidationErrorFor(x => x.CategoryId);
            }
        }
        [Fact]
        public void Validate_StartDateTooOld_ShouldHaveError()
        {
            var command = CreateValidCommand() with { StartDate = DateTime.UtcNow.AddHours(-1) };
            using (command.image)
            {
                var result = _validator.TestValidate(command);
                result.ShouldHaveValidationErrorFor(x => x.StartDate);
            }
        }
        [Fact]
        public void Validate_StartDateTooFar_ShouldHaveError()
        {
            var command = CreateValidCommand() with { StartDate = DateTime.UtcNow.AddDays(10) };
            using (command.image)
            {
                var result = _validator.TestValidate(command);
                result.ShouldHaveValidationErrorFor(x => x.StartDate);
            }
        }
        [Fact]
        public void Validate_FinishDateBeforeStartDate_ShouldHaveError()
        {
            var command = CreateValidCommand() with { StartDate = DateTime.UtcNow, FinishDate=DateTime.UtcNow.AddHours(-2) };
            using (command.image)
            {
                var result = _validator.TestValidate(command);
                result.ShouldHaveValidationErrorFor(x => x.FinishDate);
            }
        }
        [Fact]
        public void Validate_FinishDateEqualStartDate_ShouldHaveError()
        {
            var now = DateTime.UtcNow;
            var command = CreateValidCommand() with { StartDate = now, FinishDate=now };
            using (command.image)
            {
                var result = _validator.TestValidate(command);
                result.ShouldHaveValidationErrorFor(x => x.FinishDate);
            }
        }
        [Fact]
        public void Validate_ImageNull_ShouldHaveError()
        {
            var command = CreateValidCommand() with { image=null};
            using (command.image)
            {
                var result = _validator.TestValidate(command);
                result.ShouldHaveValidationErrorFor(x => x.image);
            }
        }
        [Fact]
        public void Validate_ImageNotReadable_ShouldHaveError()
        {
            var stream = new MemoryStream(new byte[] { 1, 2, 3 });
            stream.Dispose();
            var command = CreateValidCommand() with { image=stream };
            using (command.image)
            {
                var result = _validator.TestValidate(command);
                result.ShouldHaveValidationErrorFor(x => x.image);
            }
        }
        [Fact]
        public void Validate_ImageEmpty_ShouldHaveError()
        {
           
            var command = CreateValidCommand() with { image=new MemoryStream() };
            using (command.image)
            {
                var result = _validator.TestValidate(command);
                result.ShouldHaveValidationErrorFor(x => x.image);
            }
        }
        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public void Validate_FilenameEmpty_ShouldHaveError(string? filename)
        {
            var command = CreateValidCommand() with { filename = filename! };
            using (command.image)
            {
                var result = _validator.TestValidate(command);
                result.ShouldHaveValidationErrorFor(x => x.filename);
            }
        }
        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData(null)]
        public void Validate_ContentTypeEmpty_ShouldHaveError(string? contentType)
        {
            var command = CreateValidCommand() with { contentType = contentType! };
            using (command.image)
            {
                var result = _validator.TestValidate(command);
                result.ShouldHaveValidationErrorFor(x => x.contentType);
            }
        }
        [Fact]
        public void Validate_ValidCommand_ShouldNotHaveErrors()
        {
            var command = CreateValidCommand();
            using (command.image)
            {
                var result = _validator.TestValidate(command);
                result.ShouldNotHaveAnyValidationErrors();
            }
        }
    }
}
