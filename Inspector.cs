using System;
using System.Reflection;
using System.Linq;

class Program
{
    static void Main()
    {
        try
        {
            var assembly = Assembly.LoadFrom(@"C:\Program Files (x86)\Steam\steamapps\common\OxygenNotIncluded\OxygenNotIncluded_Data\Managed\Assembly-CSharp.dll");
            
            var immigration = assembly.GetType("Immigration");
            if (immigration != null)
            {
                Console.WriteLine("Immigration fields:");
                foreach (var field in immigration.GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic))
                {
                    Console.WriteLine("- " + field.Name + " : " + field.FieldType.Name);
                }
                Console.WriteLine("Immigration properties:");
                foreach (var prop in immigration.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic))
                {
                    Console.WriteLine("- " + prop.Name + " : " + prop.PropertyType.Name);
                }
            }
            
            var cgm = assembly.GetType("ChoreGroupManager");
            if (cgm != null)
            {
                Console.WriteLine("ChoreGroupManager fields:");
                foreach (var field in cgm.GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Static))
                {
                    Console.WriteLine("- " + field.Name + " : " + field.FieldType.Name);
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
    }
}
