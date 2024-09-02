
using NetArchTest.Rules;
using Xunit;
using FluentAssertions;


namespace ArchitectureTests
{
    public class ArchitctureTests
    {
        public const string DomainNameSpace = "Domain";
        public const string InfrastructureNameSpace = "Infrastructure";
        public const string ApplicationNameSpace = "Application";
        public const string PresentationNameSpace = "Presentation";
        public const string WebAPINameSpace = "SpaceOptima_API_Manufactor";

        [Fact]
        public void Domain_Should_Not_HaveDependencyOnOtherProjects()
        {
            var assembly = typeof(Domain.AssemblyReference).Assembly;
            var otherProjects = new[]
            {
                ApplicationNameSpace,
                InfrastructureNameSpace,
                PresentationNameSpace,
                WebAPINameSpace,
            };
           var testResult = Types.InAssembly(assembly).
                ShouldNot().
                HaveDependencyOnAll(otherProjects).
                GetResult();
            
            
            testResult.IsSuccessful.Should().BeTrue();
        }

        [Fact]
        public void Application_Should_Not_HaveDependencyOnOtherProjects()
        {
            var assembly = typeof(Application.AssemblyReference).Assembly;
            var otherProjects = new[]
            {
                InfrastructureNameSpace,
                PresentationNameSpace,
                WebAPINameSpace,
            };
            var testResult = Types.InAssembly(assembly).
                 ShouldNot().
                 HaveDependencyOnAll(otherProjects).
                 GetResult();


            testResult.IsSuccessful.Should().BeTrue();
        }

        [Fact]
        public void Presentation_Should_Not_HaveDependencyOnOtherProjects()
        {
            var assembly = typeof(Presentation.AssemblyReference).Assembly;
            var otherProjects = new[]
            {
                InfrastructureNameSpace,
                WebAPINameSpace,
            };
            var testResult = Types.InAssembly(assembly).
                 ShouldNot().
                 HaveDependencyOnAll(otherProjects).
                 GetResult();


            testResult.IsSuccessful.Should().BeTrue();
        }

        [Fact]
        public void Infrastructure_Should_Not_HaveDependencyOnOtherProjects()
        {
            var assembly = typeof(Infrastracture.AssemblyReference).Assembly;
            var otherProjects = new[]
            {
                
                PresentationNameSpace,
                WebAPINameSpace,
            };
            var testResult = Types.InAssembly(assembly).
                 ShouldNot().
                 HaveDependencyOnAll(otherProjects).
                 GetResult();


            testResult.IsSuccessful.Should().BeTrue();
        }
    }
}
