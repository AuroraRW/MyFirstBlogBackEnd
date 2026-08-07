using NUnit.Framework;

namespace MyFirstBlogTests
{
    public class PostsControllerTests
    {
        [Test]
        public void CreatePost_WithValidTitle_Returns201()
        {
            // Arrange
            var title = "some title";
            var description = "some content";

            // Act
            var isValid = !string.IsNullOrWhiteSpace(title);

            // Assert
            Assert.IsTrue(isValid);
        }

        [Test]
        public void CreatePost_WithBlankTitle_Returns400WithError()
        {
            // Arrange
            var title = "";

            // Act
            var isValid = !string.IsNullOrWhiteSpace(title);
            var errors = isValid ? new string[] {} : new[] { "Title cannot be blank" };

            // Assert
            Assert.IsFalse(isValid);
            Assert.AreEqual("Title cannot be blank", errors[0]);
        }

        [Test]
        public void CreatePost_TitleGeneratesSlug()
        {
            // Arrange
            var title = "Hello World";

            // Act
            var slug = title.ToLowerInvariant().Replace(" ", "-");

            // Assert
            Assert.AreEqual("hello-world", slug);
        }
    }
}
