// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.Collections;
using Autofac.Extras.CommonServiceLocator.Specification.Test.Components;
using CommonServiceLocator;

namespace Autofac.Extras.CommonServiceLocator.Specification.Test;

public sealed class ServiceLocatorTests
{
    [Fact]
    public void GetAllInstancesGenericOverloadMatchesNonGeneric()
    {
        var locator = CreateLocator();

        var genericLoggers = locator.GetAllInstances<ILogger>();
        var plainLoggers = locator.GetAllInstances(typeof(ILogger));
        Assert.Equal(genericLoggers, plainLoggers);
    }

    [Fact]
    public void GetAllInstancesUnregisteredServiceReturnsEmpty()
    {
        var locator = CreateLocator();

        var instances = locator.GetAllInstances<IDictionary>();
        Assert.NotNull(instances);
        Assert.Empty(instances);
    }

    [Fact]
    public void GetAllInstancesReturnsEveryRegistration()
    {
        var locator = CreateLocator();

        var instances = locator.GetAllInstances<ILogger>();
        Assert.Equal(2, instances.Count());
    }

    [Fact]
    public void GetInstanceUnregisteredServiceThrowsActivationException()
    {
        var locator = CreateLocator();

        Assert.Throws<ActivationException>(() => locator.GetInstance<IDictionary>());
    }

    [Fact]
    public void GetInstanceGenericOverloadMatchesNonGeneric()
    {
        var locator = CreateLocator();

        Assert.Equal(
            locator.GetInstance<ILogger>().GetType(),
            locator.GetInstance(typeof(ILogger), null).GetType());
    }

    [Fact]
    public void GetInstanceGenericOverloadWithNameMatchesNonGeneric()
    {
        var locator = CreateLocator();

        Assert.Equal(
            locator.GetInstance<ILogger>(typeof(AdvancedLogger).FullName).GetType(),
            locator.GetInstance(typeof(ILogger), typeof(AdvancedLogger).FullName).GetType());
    }

    [Fact]
    public void GetInstanceEmptyNameThrowsActivationException()
    {
        var locator = CreateLocator();

        Assert.Throws<ActivationException>(() => locator.GetInstance<ILogger>(""));
    }

    [Fact]
    public void GetInstanceWithNameReturnsNamedRegistration()
    {
        var locator = CreateLocator();

        var instance = locator.GetInstance<ILogger>(typeof(AdvancedLogger).FullName);
        Assert.IsType<AdvancedLogger>(instance);
    }

    [Fact]
    public void GetInstanceNullNameReturnsDefaultRegistration()
    {
        var locator = CreateLocator();

        Assert.Equal(
            locator.GetInstance<ILogger>().GetType(),
            locator.GetInstance<ILogger>(null).GetType());
    }

    [Fact]
    public void GetInstanceWithoutNameReturnsInstance()
    {
        var locator = CreateLocator();

        var instance = locator.GetInstance<ILogger>();
        Assert.NotNull(instance);
    }

    [Fact]
    public void GetInstanceUnknownNameThrowsActivationException()
    {
        var locator = CreateLocator();

        Assert.Throws<ActivationException>(() => locator.GetInstance<ILogger>("test"));
    }

    private static AutofacServiceLocator CreateLocator()
    {
        var builder = new ContainerBuilder();

        builder
            .RegisterType<SimpleLogger>()
            .Named<ILogger>(typeof(SimpleLogger).FullName!)
            .SingleInstance()
            .As<ILogger>();

        builder
            .RegisterType<AdvancedLogger>()
            .Named<ILogger>(typeof(AdvancedLogger).FullName!)
            .SingleInstance()
            .As<ILogger>();

        var container = builder.Build();

        return new AutofacServiceLocator(container);
    }
}
