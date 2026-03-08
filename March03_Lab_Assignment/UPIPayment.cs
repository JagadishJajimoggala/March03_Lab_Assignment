using System;

namespace March03_Lab_Assignment
{
    public class UPIPayment : Payment
    {
        double fixedTransactionFee;

        public double FixedTransactionFee
        {
            get { return fixedTransactionFee; }
            set { fixedTransactionFee = value; }
        }

        public UPIPayment(string payerName, double amount, double fixedTransactionFee) : base(payerName, amount)
        {
            this.fixedTransactionFee = fixedTransactionFee;
        }
        public override int CalculateRewardPoints()
        {
            int basePoints = base.CalculateRewardPoints();
            if(Amount > 5000)
            {
                return basePoints + 100;
            }
            return basePoints;
        }
        public override double CalculateTransactionFee()
        {
            return fixedTransactionFee;
        }

    }
}
