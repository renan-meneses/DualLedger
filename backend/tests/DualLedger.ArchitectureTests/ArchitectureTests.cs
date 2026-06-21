using DualLedger.Application.DTOs;
using DualLedger.Domain.Entities;
using DualLedger.Domain.Interfaces;
using DualLedger.WebApi.Controllers;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace DualLedger.ArchitectureTests;

public class ArchitectureTests
{
    private static readonly Assembly DomainAssembly = typeof(User).Assembly;
    private static readonly Assembly ApplicationAssembly = typeof(UserDto).Assembly;
    private static readonly Assembly InfrastructureAssembly = typeof(Infrastructure.Data.DbSession).Assembly;
    private static readonly Assembly WebApiAssembly = typeof(AccountsController).Assembly;

    [Fact]
    public void Domain_ShouldNotDependOn_Application()
    {
        var referenced = DomainAssembly.GetReferencedAssemblies().Select(a => a.FullName);
        referenced.Should().NotContain(a => a!.StartsWith("DualLedger.Application"));
    }

    [Fact]
    public void Domain_ShouldNotDependOn_Infrastructure()
    {
        var referenced = DomainAssembly.GetReferencedAssemblies().Select(a => a.FullName);
        referenced.Should().NotContain(a => a!.StartsWith("DualLedger.Infrastructure"));
    }

    [Fact]
    public void Domain_ShouldNotDependOn_WebApi()
    {
        var referenced = DomainAssembly.GetReferencedAssemblies().Select(a => a.FullName);
        referenced.Should().NotContain(a => a!.StartsWith("DualLedger.WebApi"));
    }

    [Fact]
    public void Application_ShouldNotDependOn_Infrastructure()
    {
        var referenced = ApplicationAssembly.GetReferencedAssemblies().Select(a => a.FullName);
        referenced.Should().NotContain(a => a!.StartsWith("DualLedger.Infrastructure"));
    }

    [Fact]
    public void Application_ShouldNotDependOn_WebApi()
    {
        var referenced = ApplicationAssembly.GetReferencedAssemblies().Select(a => a.FullName);
        referenced.Should().NotContain(a => a!.StartsWith("DualLedger.WebApi"));
    }

    [Fact]
    public void Infrastructure_ShouldNotDependOn_WebApi()
    {
        var referenced = InfrastructureAssembly.GetReferencedAssemblies().Select(a => a.FullName);
        referenced.Should().NotContain(a => a!.StartsWith("DualLedger.WebApi"));
    }

    [Fact]
    public void DomainEntities_ShouldHavePrivateParameterlessConstructor()
    {
        var entityTypes = DomainAssembly.GetTypes()
            .Where(t => t.Namespace == "DualLedger.Domain.Entities" && t.IsSealed && !t.IsAbstract);

        foreach (var entity in entityTypes)
        {
            var ctor = entity.GetConstructors(BindingFlags.Instance | BindingFlags.NonPublic)
                .FirstOrDefault(c => c.GetParameters().Length == 0);
            ctor.Should().NotBeNull($"Entity {entity.Name} must have a private parameterless constructor for Dapper");
        }
    }

    [Fact]
    public void ControllerMethods_ShouldReturn_IActionResult()
    {
        var controllers = WebApiAssembly.GetTypes()
            .Where(t => t.Name.EndsWith("Controller") && !t.IsAbstract);

        foreach (var controller in controllers)
        {
            var methods = controller.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Where(m => m.ReturnType != typeof(void));

            foreach (var method in methods)
            {
                method.ReturnType.Should().Match<Type>(t =>
                    t == typeof(IActionResult) ||
                    t.IsGenericType && t.GetGenericTypeDefinition() == typeof(Task<>) &&
                    t.GetGenericArguments()[0] == typeof(IActionResult),
                    $"Method {controller.Name}.{method.Name} should return IActionResult or Task<IActionResult>");
            }
        }
    }
}
