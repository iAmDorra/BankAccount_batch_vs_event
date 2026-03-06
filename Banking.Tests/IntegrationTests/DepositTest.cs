using Banking.Application;
using Castle.Core.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NFluent;
using NSubstitute;
using System;

namespace Banking.Tests.IntegrationTests
{
    [TestClass]
    public class DepositTest
    {
        [TestMethod]
        public void Should()
        {
            Microsoft.Extensions.Logging.ILoggerFactory loggerFactory = Substitute.For<Microsoft.Extensions.Logging.ILoggerFactory>();
            var depositFunction = new BankAccount.Deposit(loggerFactory);

        }
    }
}
