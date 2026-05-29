using System;
using System.Collections.Generic;
using System.Text;

namespace PM_04
{
    public class PayrollCalculator
    {
        // business rules contstants
        public const double HOURLY_RATE = 950.00;
        public const double UIF_RATE = 0.01;
        public const double MEMBERSHIP_RATE = 0.13;
        public const double PAYE_TAX_RATE = 0.25;
        public const double DEPENDANT_REBATE_FACTOR = 0.0575;

        public double CalculateGrossPay(double hoursWorked)
        {
            return hoursWorked * HOURLY_RATE;
        }

        public double CalculateUIF(double grossPay)
        {
            return grossPay * UIF_RATE;
        }

        public double CalculateMembershipFee(double grossPay)
        {
            return grossPay * MEMBERSHIP_RATE;
        }

        public double CalculatePAYE(double grossPay, int dependents)
        {
            double taxableAmount = grossPay - (grossPay * DEPENDANT_REBATE_FACTOR * dependents);
            return taxableAmount > 0 ? taxableAmount * PAYE_TAX_RATE : 0;
        }

        public double CalculateNetPay(double grossPay, double uif, double paye, double membership)
        {
            return grossPay - uif - paye - membership;
        }
    }
}
