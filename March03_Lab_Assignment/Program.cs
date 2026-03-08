using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace March03_Lab_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the number of Payments : ");
            int n = Convert.ToInt32(Console.ReadLine());
            //Create an array of payment
            Payment[] p = new Payment[n];

            for(int i = 0; i < n; i++)
            {
                Console.Write("Enter the Payment Type (1-CreditCard, 2-UPI) : ");
                int type = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter the Payer Name : ");
                string name = Console.ReadLine();

                Console.Write("Enter the Amount : ");
                double amount = Convert.ToDouble(Console.ReadLine());

                if(type == 1)
                {
                    Console.Write("Enter the Processing Charge Percentage : ");
                    double Percentage = Convert.ToDouble(Console.ReadLine());
                    Console.WriteLine();

                    p[i] = new CreditCardPayment(name, amount, Percentage);
                }
                else if (type == 2)
                {
                    Console.Write("Enter the Transaction Fee : ");
                    double Fee = Convert.ToDouble(Console.ReadLine());
                    Console.WriteLine();

                    p[i] = new UPIPayment(name, amount, Fee);
                }
                else
                {
                    Console.WriteLine("Invalid Payment");
                    i--;
                }
            }
            

            double TotalTransactionFee = 0;
            double TotalRewardPoints = 0;

            foreach(Payment payment in p)
            {
                if(payment != null)
                {
                    TotalTransactionFee += payment.CalculateTransactionFee();
                    TotalRewardPoints += payment.CalculateRewardPoints();
                }
            }
            //Display Final Totals
            Console.WriteLine($"TotalTransactionFee : {TotalTransactionFee}");
            Console.WriteLine($"TotalRewardPoints : {TotalRewardPoints}");
            Console.WriteLine();

            //Payment with Highest Transaction Fee
            double Maxfee = 0;
            Payment maxPayment = null;

            for (int i = 0; i < p.Length; i++)
            {
                if(p[i] != null)
                {
                    double fee = p[i].CalculateTransactionFee();
                    if (fee > Maxfee)
                    {
                        //Store the Max Value
                        Maxfee = fee;
                        //Keep the object reference
                        maxPayment = p[i];
                    }
                }
            }
            Console.WriteLine("Payment With Highest Transaction Fee : ");
            Console.WriteLine("Payer Name : " + maxPayment.PayerName);
            Console.WriteLine("Transaction Fee : " + Maxfee);
            Console.WriteLine();

            //Count Payment Types

            int CreditCount = 0;
            int UPICount = 0;

            foreach(Payment payment in p)
            {
                if (payment != null)
                {
                    if(payment is CreditCardPayment)
                    {
                        CreditCount++;
                    }
                    else
                    {
                        UPICount++;
                    }
                }
            }
            Console.WriteLine();
            Console.WriteLine($"Number of Credit Card Payments : {CreditCount}");
            Console.WriteLine($"Number of UPI Card Payments : {UPICount}");
        }
    }
}
