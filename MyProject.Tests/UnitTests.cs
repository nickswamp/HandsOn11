using System;
using Xunit;
using Moq;
using MyProject;

namespace MyProject.Tests
{
    // Helper class to test protected methods in A
    public class TestableA : A 
    {
        public static int CallProtectedF3(int x) 
        {
            return f3(x);
        }
    }

    public class ClassATests
    {
        [Fact]
        public void F1_ShouldAddOne()
        {
            Assert.Equal(2, A.f1(1));
        }

        [Fact]
        public void F2_ShouldAddTwo_WhenInternal()
        {
            // Works because of InternalsVisibleTo
            Assert.Equal(4, A.f2(2));
        }

        [Fact]
        public void F3_ShouldAddThree_WhenProtected()
        {
            // Tested via our TestableA subclass
            Assert.Equal(6, TestableA.CallProtectedF3(3));
        }

        [Theory]
        [InlineData(5, 2, 2.0)] // Tests the integer division truncation
        [InlineData(10, 5, 2.0)]
        public void F5_ShouldDivideAndReturnDouble(int x, int y, double expected)
        {
            Assert.Equal(expected, A.f5(x, y));
        }

        [Fact]
        public void F5_ShouldThrowDivideByZero_WhenYIsZero()
        {
            Assert.Throws<DivideByZeroException>(() => A.f5(5, 0));
        }

        [Fact]
        public void F6_ShouldAddFive_WhenPositive()
        {
            Assert.Equal(8, A.f6(3));
        }

        [Fact]
        public void F6_ShouldThrowException_WhenNegative()
        {
            var ex = Assert.Throws<Exception>(() => A.f6(-1));
            Assert.Equal("x can't be negative", ex.Message);
        }

        [Fact]
        public void F7_ShouldAppendString()
        {
            Assert.Equal("hello more stuff", A.f7("hello"));
        }
    }

    public class ClassBTests
    {
        [Fact]
        public void G1_ShouldCallF8OnDependency_AndReturnMockedResult()
        {
            //We use Moq to bypass the database call 
            var mockA = new Mock<IA>();
            
            //When f8 is called with any integer return 99
            mockA.Setup(m => m.f8(It.IsAny<int>())).Returns(99);

            // Act: Pass the mock object into B.g1
            var result = B.g1(10, mockA.Object);

            // 
            Assert.Equal(99, result);
            
            // Verify that g1 actually attempted to call f8 exactly once with the number 10
            mockA.Verify(m => m.f8(10), Times.Once); 
        }
    }
}