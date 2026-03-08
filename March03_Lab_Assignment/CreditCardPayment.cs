using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace March03_Lab_Assignment
{
    public class CreditCardPayment : Payment
    {
        //fields
        double processingChargePercentage;

        //Property
        public double ProcessingChargePercentage
        {
            get { return processingChargePercentage; }
            set { processingChargePercentage = value; }
        }
        //Constructor
        public CreditCardPayment(string payerName, double amount, double processingChargePercentage) : base( payerName, amount)
        {
            this.processingChargePercentage = processingChargePercentage;
        }
        public override int CalculateRewardPoints()
        {
            return (int)(Amount / 100) * 2;
        }
        public override double CalculateTransactionFee()
        {
           
            return Amount * (processingChargePercentage / 100);
        }
    }
}
