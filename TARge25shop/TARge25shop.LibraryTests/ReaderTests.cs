using TARge25shop.ApplicationServices.Services;
using TARge25shop.Core.Dto;
using Xunit;

namespace TARge25shop.LibraryTests
{
    public class ReaderTests
    {
        // X7 - Lugeja lisamine
        [Fact]
        public async Task Should_CreateReader()
        {
            // Arrange
            using var data = new MockLibraryData();
            var service = new ReaderServices(data.Context);

            var dto = new ReaderDto
            {
                FullName = "Test Reader",
                Email = "reader@example.test"
            };

            // Act
            var result = await service.Create(dto);

            // Assert
            Assert.NotNull(result);

            data.Context.ChangeTracker.Clear();

            var savedReader = await service.DetailAsync(result.Id);

            Assert.NotNull(savedReader);
            Assert.Equal(dto.FullName, savedReader.FullName);
            Assert.Equal(dto.Email, savedReader.Email);
        }
    }
}