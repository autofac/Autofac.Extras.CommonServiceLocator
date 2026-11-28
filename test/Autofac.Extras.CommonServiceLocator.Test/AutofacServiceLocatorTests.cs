// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace Autofac.Extras.CommonServiceLocator.Test;

public sealed class AutofacServiceLocatorTests
{
    [Fact]
    public void Ctor_NullComponentContext()
    {
        Assert.Throws<ArgumentNullException>(() => new AutofacServiceLocator(null!));
    }
}
