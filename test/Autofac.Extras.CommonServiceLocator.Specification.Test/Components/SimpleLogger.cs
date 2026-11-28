// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace Autofac.Extras.CommonServiceLocator.Specification.Test.Components;

public class SimpleLogger : ILogger
{
    public void Log(string msg)
    {
        Console.WriteLine(msg);
    }
}
