using Microsoft.VisualStudio.TestTools.UnitTesting;
using PM_04;

namespace MzansiPayroll.Tests
{

    [TestClass]
    public class PayrollTests
    {
        private PayrollCalculator _calculator;

        public TestContext TestContext { get; set; }

        [TestInitialize]
        public void Setup()
        {
            _calculator = new PayrollCalculator();
        }

        [TestMethod]
        [TestCategory("Payroll Calculations")]
        public void CalculateGrossPay_ValidHours_ReturnsCorrectProduct()
        {
            double hours = 40;
            double expectedGross = 40 * 950.00; // R38000 

            double actualGross = _calculator.CalculateGrossPay(hours);

            TestContext.WriteLine($"Testing Gross Pay: Hours={hours}, Expected={expectedGross}, Actual={actualGross}");
            Assert.AreEqual(expectedGross, actualGross, 0.001, "Gross Pay calculation error.");
        }

        [TestMethod]
        [TestCategory("Payroll Calculations")]
        public void CalculatePAYE_WithDependents_AppliesRebateCorrectly()
        {
            double grossPay = 10000;
            int dependents = 2;
            // verification: (10000 - (10000 * 0.0575 * 2)) * 25% = (10000 - 1150) * 0.25 = 2212.50
            double expectedPaye = 2212.50;

            double actualPaye = _calculator.CalculatePAYE(grossPay, dependents);

            TestContext.WriteLine($"Testing PAYE: Gross={grossPay}, Deps={dependents}, Expected={expectedPaye}, Actual={actualPaye}");
            Assert.AreEqual(expectedPaye, actualPaye, 0.001, "PAYE calculation error.");
        }

        [TestMethod]
        [TestCategory("Payroll Calculations")]
        public void CalculateNetPay_ValidInputs_DeductsAllComponents()
        {
            double gross = 50000;
            double uif = 500;
            double paye = 10000;
            double membership = 6500;
            double expectedNet = 50000 - 500 - 10000 - 6500; // R33000

            double actualNet = _calculator.CalculateNetPay(gross, uif, paye, membership);

            TestContext.WriteLine($"Testing Net Pay: Expected={expectedNet}, Actual={actualNet}");
            Assert.AreEqual(expectedNet, actualNet, 0.001, "Net Pay calculation error.");
        }

        [TestMethod]
        [TestCategory("Payroll Calculations")]
        public void CalculateUIF_ValidGross_ReturnsOnePercent()
        {
            double grossPay = 10000;
            double expectedUIF = 100.00;

            double actualUIF = _calculator.CalculateUIF(grossPay);

            TestContext.WriteLine($"Testing UIF: Gross={grossPay}, Expected={expectedUIF}, Actual={actualUIF}");
            Assert.AreEqual(expectedUIF, actualUIF, 0.001, "UIF calculation error.");
        }

        [TestMethod]
        [TestCategory("Payroll Calculations")]
        public void CalculateMembershipFee_ZeroGross_ReturnsZeroFee()
        {
            double grossPay = 0;
            double expectedFee = 0;

            double actualFee = _calculator.CalculateMembershipFee(grossPay);

            TestContext.WriteLine($"Edge Case Testing - Membership: Gross={grossPay}, Expected={expectedFee}, Actual={actualFee}");
            Assert.AreEqual(expectedFee, actualFee, 0.001, "Membership fee should be R0 when gross pay is zero.");
        }
    }
}
