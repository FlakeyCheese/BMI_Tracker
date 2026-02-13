using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BMI_Tracker
{
    internal class BMI
    {
        decimal weight;
        decimal height;
        public decimal bmi;
        DateTime recordDate;
        

        public BMI(decimal weight, decimal height, DateTime recordDate)
        {
            this.weight = weight;
            this.height = height;
            this.recordDate = recordDate;
            
            try
            {
                this.bmi = weight / (height * height);
            }
            catch (Exception ex)
            { 
            }
            bmi = Decimal.Round(bmi, 2);
        }
    }
}
