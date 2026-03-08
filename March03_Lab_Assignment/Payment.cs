using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace March03_Lab_Assignment
{
    public abstract class Payment
    {
        //fields
        private string payerName;
        private double amount;

        //constructor
        public Payment(string payerName, double amount)
        {
            this.payerName = payerName;
            this.amount = amount;
        }
        //Properties
        public string PayerName
        {
            get { return payerName; }
            set { payerName = value; }
        }
        public double Amount
        {
            get { return amount; }
            set { amount = value; }
        }

        //Methods
        public abstract double CalculateTransactionFee();
        public virtual int CalculateRewardPoints()
        {
            return (int)(Amount / 100);
        }
        public virtual void DisplayPaymentDetails()
        {
            Console.WriteLine($"Name            : {payerName}");
            Console.WriteLine($"Amount          : {amount}");
            Console.WriteLine($"Calculate Fee   : {CalculateTransactionFee()}");
            Console.WriteLine($"Reward Points   : {CalculateRewardPoints()}");
        }
    }
}
