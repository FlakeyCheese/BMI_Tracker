using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BMI_Tracker
{
    public class BMI//class has to be public for XML serialization to work
    {
      public decimal weight;
      public  decimal height;
      public decimal bmi;
      public  DateTime recordDate;
        
        public BMI()//parameterless constructor is required for XML serialization to work
        {
            weight = 0;
            height = 0;
            bmi = 0;
            recordDate = DateTime.Now;
        }
        public BMI(decimal weight, decimal height, DateTime recordDate)//constructor to initialize the properties
        {
            this.weight = weight;
            this.height = height;
            this.recordDate = recordDate;
            
            try
            {
                this.bmi = weight / (height * height);//BMI formula: weight (kg) / (height (m) * height (m))
            }
            catch (Exception ex)
            { 
            }
            bmi = Decimal.Round(bmi, 2);
        }
    }
}
