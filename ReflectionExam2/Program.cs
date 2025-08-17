


using System.Reflection;
using System.Reflection.Metadata;

namespace ReflectionExam2
{
    public class MyClass
    {
        public int Property1 { get; set; }

        public void Method1()
        {
            Console.WriteLine("\t Method1 is executed");
        }

        public void Method2(int value1, string value2)
        {
            Console.WriteLine($"\t Method2 is executed with paratmetrs {value1} ,{value2}");
        }
    }

    public class Program
    {
        static string GetParameterList(ParameterInfo[] parameters)
        {
            return string.Join(", ", parameters.Select(parameter => $"{parameter.ParameterType} {parameter.Name}"));
        }

        static void Main(string[] args)
        {
            Type MyClassType = typeof(MyClass);

            Console.WriteLine($"Type Name : {MyClassType.Name}");
            Console.WriteLine($"Full Name : {MyClassType.FullName}");


            Console.WriteLine($"\nProperty\n");
            foreach (var method in MyClassType.GetMethods())
            {
                Console.WriteLine($"\t{method.ReturnType} {method.Name} ({GetParameterList(method.GetParameters())})");
            }


            object myClassInstance = Activator.CreateInstance(MyClassType);


            MyClassType.GetProperty("Property1").SetValue(myClassInstance, 42);

            Console.WriteLine("Set Property1 to 42 using Reflection:!");


            Console.WriteLine("Get Property1 is value using  Reflection:!");

            int Property1Value = (int)MyClassType.GetProperty("Property1").GetValue(myClassInstance);
            Console.WriteLine($"\t Property1  value :{Property1Value}");

            Console.WriteLine($"\n Execuate Method1 using Reflection : \n");
            MyClassType.GetMethod("Method1").Invoke(MyClassType, null);

            object[] paramters = { 100, "Abdullah bawazeer" };
            MyClassType.GetMethod("Method2").Invoke(myClassInstance, paramters);        

            Console.ReadKey();
        }
    }
}

//// استيراد مكتبة System.Reflection التي تسمح باستخدام الـ Reflection
//using System.Reflection;

//// إنشاء namespace لتجميع الكلاسات
//namespace ReflectionExam2
//{
//    // تعريف كلاس بسيط يحتوي على خاصية وميثودين
//    public class MyClass
//    {
//        // خاصية عامة من نوع string
//        public string Property1 { get; set; }

//        // ميثود بدون معاملات
//        public void Method1()
//        {
//            Console.WriteLine("\t Method1 is executed");
//        }

//        // ميثود بمعاملين
//        public void Method2(int value1, string value2)
//        {
//            Console.WriteLine($"\t Method2 is executed with parameters {value1}, {value2}");
//        }
//    }

//    // كلاس التنفيذ الرئيسي
//    public class Program
//    {
//        // دالة مساعدة تقوم بتحويل قائمة المعاملات إلى سلسلة نصية مفهومة
//        static string GetParameterList(ParameterInfo[] parameters)
//        {
//            // دمج المعاملات في سلسلة واحدة مثل: "int value1, string value2"
//            return string.Join(", ", parameters.Select(parameter => $"{parameter.ParameterType} {parameter.Name}"));
//        }

//        // نقطة البداية الرئيسية للبرنامج
//        static void Main(string[] args)
//        {
//            // الحصول على كائن Type الذي يمثل كلاس MyClass
//            Type MyClassType = typeof(MyClass);

//            // طباعة اسم الكلاس فقط
//            Console.WriteLine($"Type Name : {MyClassType.Name}");

//            // طباعة الاسم الكامل مع الـ Namespace
//            Console.WriteLine($"Full Name : {MyClassType.FullName}");

//            // طباعة عنوان للقسم التالي
//            Console.WriteLine($"\nMethods\n");

//            // الحصول على كل الميثودات العامة المعرفة في MyClass فقط (بدون الموروثة)
//            foreach (var method in MyClassType.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
//            {
//                // طباعة نوع الإرجاع، اسم الميثود، والمعاملات إن وُجدت
//                Console.WriteLine($"\t{method.ReturnType} {method.Name} ({GetParameterList(method.GetParameters())})");
//            }

//            // إنشاء كائن من MyClass باستخدام Activator.CreateInstance
//            object myClassInstance = Activator.CreateInstance(MyClassType);

//            // الحصول على الخاصية "Property1"
//            var prop = MyClassType.GetProperty("Property1");

//            // التحقق من أن الخاصية موجودة وقابلة للكتابة
//            if (prop != null && prop.CanWrite)
//            {
//                // تعيين قيمة للخاصية في الكائن المنشأ
//                prop.SetValue(myClassInstance, "Hello Reflection!");

//                // إعلام المستخدم بأن القيمة تم تعيينها
//                Console.WriteLine("Set Property1 to 'Hello Reflection!' using Reflection.");
//            }

//            // التحقق من أن الخاصية موجودة وقابلة للقراءة
//            if (prop != null && prop.CanRead)
//            {
//                // الحصول على القيمة الحالية للخاصية من الكائن
//                string value = (string)prop.GetValue(myClassInstance);

//                // طباعة القيمة المقروءة
//                Console.WriteLine($"Get Property1 value using Reflection: {value}");
//            }

//            // انتظار المستخدم للضغط على زر قبل إنهاء التطبيق
//            Console.ReadKey();
//        }
//    }
//}

