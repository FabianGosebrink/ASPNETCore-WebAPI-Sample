using SampleWebApiAspNetCore.Helpers;
using SampleWebApiAspNetCore.Models;

namespace SampleWebApiAspNetCore.Tests
{
    public class QueryParametersExtensionsTests
    {
        [Theory]
        [InlineData("Name")]
        [InlineData("name")]
        [InlineData("Calories desc")]
        [InlineData("created ASC")]
        public void HasValidOrderBy_KnownFieldAndDirection_ReturnsTrue(string orderBy)
        {
            // Arrange
            var queryParameters = new QueryParameters { OrderBy = orderBy };

            // Act
            var result = queryParameters.HasValidOrderBy();

            // Assert
            Assert.True(result);
        }

        [Theory]
        [InlineData("")]
        [InlineData("Unknown")]
        [InlineData("Name sideways")]
        [InlineData("Name desc extra")]
        [InlineData("Name.GetType()")]
        public void HasValidOrderBy_UnknownFieldOrDirection_ReturnsFalse(string orderBy)
        {
            // Arrange
            var queryParameters = new QueryParameters { OrderBy = orderBy };

            // Act
            var result = queryParameters.HasValidOrderBy();

            // Assert
            Assert.False(result);
        }

        [Theory]
        [InlineData(0, 0)]
        [InlineData(4, 1)]
        [InlineData(5, 1)]
        [InlineData(6, 2)]
        [InlineData(10, 2)]
        public void GetTotalPages_RoundsUp(int totalCount, int expectedPages)
        {
            // Arrange
            var queryParameters = new QueryParameters { PageCount = 5 };

            // Act
            var result = queryParameters.GetTotalPages(totalCount);

            // Assert
            Assert.Equal(expectedPages, result);
        }
    }
}
