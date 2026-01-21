using System;
namespace SalaryHelperApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Gross Salary (AZN): ");
            int grossSalary = int.Parse(Console.ReadLine());
            Console.Write("Marital Status (m/M: Married, s/S: Single, w/W: Widowed): ");
            char maritalStatus = char.Parse(Console.ReadLine());
            int numberOfChildren = 0;
            if (maritalStatus == 'm' || maritalStatus == 'M')
            {
                Console.Write("Number of children: ");
                numberOfChildren = int.Parse(Console.ReadLine());
            }
            Console.Write("Disability Status (y/Y: Yes, n/N: No): ");
            char isDisabledChar = char.Parse(Console.ReadLine());
            bool isDisabled = (isDisabledChar == 'y' || isDisabledChar == 'Y');
            double familyAllowance = (maritalStatus == 'm' || maritalStatus == 'M') ? 50 : 0;
            double childAllowance = 0;
            if (numberOfChildren >= 1) childAllowance += 30;
            if (numberOfChildren >= 2) childAllowance += 25;
            if (numberOfChildren >= 3) childAllowance += 20;
            if (numberOfChildren > 3) childAllowance += (numberOfChildren - 3) * 15;
            double totalAllowance = familyAllowance + childAllowance;
            double taxRate = 0;
            if (grossSalary <= 1000)
                taxRate = 0.15;
            else if (grossSalary <= 2000)
                taxRate = 0.20;
            else if (grossSalary <= 3000)
                taxRate = 0.25;
            else
                taxRate = 0.30;
            if (isDisabled)
                taxRate /= 2;
            double taxAmount = grossSalary * taxRate;
            double netSalary = grossSalary - taxAmount + totalAllowance;
            int roundedNetSalary = (int)Math.Round(netSalary);
            int[] denominations = { 200, 100, 50, 20, 10, 5, 1 };
            int[] counts = new int[denominations.Length];

            int remainingAmount = roundedNetSalary;
            for (int i = 0; i < denominations.Length; i++)
            {
                counts[i] = remainingAmount / denominations[i];
                remainingAmount %= denominations[i];
            }

            Console.WriteLine($"\nFamily Allowance: {familyAllowance:F2} AZN");
            Console.WriteLine($"Child Allowance: {childAllowance:F2} AZN");
            Console.WriteLine($"Income Tax Rate: {taxRate * 100:F2} %");
            Console.WriteLine($"Income Tax Amount: {taxAmount:F2} AZN");
            Console.WriteLine($"Gross Salary: {grossSalary:F2} AZN");
            Console.WriteLine($"Net Salary: {netSalary:F2} AZN");
            Console.WriteLine("\nCurrency Breakdown:");
            for (int i = 0; i < denominations.Length; i++)
            {
                Console.WriteLine($"{denominations[i]} AZN: {counts[i]} pieces");
            }
        }
    }
}