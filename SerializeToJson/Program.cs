//using System;
//using System.IO;
//using System.Runtime.Serialization.Json;


//[Serializable]
//public class Person
//{
//    public string Name { get; set; }
//    public int Age { get; set; }
//}


//class Program
//{
//    static void Main()
//    {
//        // Create an instance of the Person class
//        Person person = new Person { Name = "Mohammed Abu-Hadhoud", Age = 30 };


//        // JSON serialization
//        DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(Person));
//        using (MemoryStream stream = new MemoryStream())
//        {
//            serializer.WriteObject(stream, person);
//            string jsonString = System.Text.Encoding.UTF8.GetString(stream.ToArray());


//            // Save the JSON string to a file (optional)
//            File.WriteAllText("person.json", jsonString);
//        }


//        // Deserialize the object back
//        using (FileStream stream = new FileStream("person.json", FileMode.Open))
//        {
//            Person deserializedPerson = (Person)serializer.ReadObject(stream);
//            Console.WriteLine($"Name: {deserializedPerson.Name}, Age: {deserializedPerson.Age}");
//        }
//    }
//}


// other Exam
using System.Runtime.Serialization.Json;
using System.Text.Json.Serialization;

[Serializable]
public class Subject
{
    public string Name { get; set; }
    public int Score { get; set; }
}

class Program
{
    static void Main()
    {
        Subject subject = new Subject() { Name = "Math", Score = 100 };
        DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(Subject));
        /// Seriliaze
        using(MemoryStream streem= new MemoryStream())
        {
            serializer.WriteObject(streem, subject);
            string JsonString = System.Text.Encoding.UTF8.GetString(streem.ToArray());
            File.WriteAllText("Sunbejct.json" , JsonString);
        }

        //DeSeriliaze
        using(FileStream streem = new FileStream("Sunbejct.json" ,FileMode.Open))
        {
            Subject DeSeriliazeSubject = (Subject)serializer.ReadObject(streem);
            Console.WriteLine($"Subject Name : {DeSeriliazeSubject.Name} and Score = {DeSeriliazeSubject.Score}");
        }
    }
}