using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BMI_Tracker
{
    internal static class FileHelper// Class to handle file operations for BMI data
    {
        private static readonly string FilePath = "bmis.xml";
        public static void SaveToFile(List<BMI> bmis)// Method to save BMI data to an XML file
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<BMI>));// Create an XML serializer for a list of BMI objects
            using (StreamWriter writer = new StreamWriter(FilePath))// Use a StreamWriter to write the serialized data to the specified file path
            {
                serializer.Serialize(writer, bmis);// Serialize the list of BMI objects and write it to the file
            }
        }
        public static List<BMI> LoadFromFile()// Method to load BMI data from an XML file
        {
            if (!File.Exists(FilePath))
                return new List<BMI>(); // Return empty list if file doesn't exist

            XmlSerializer serializer = new XmlSerializer(typeof(List<BMI>));// Create an XML serializer for a list of BMI objects
            using (StreamReader reader = new StreamReader(FilePath))// Use a StreamReader to read the serialized data from the specified file path
            {
                return (List<BMI>)serializer.Deserialize(reader);// Deserialize the XML data from the file and return it as a list of BMI objects
            }
        }
    }
}
