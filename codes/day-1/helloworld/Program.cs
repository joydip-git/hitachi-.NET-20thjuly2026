using System;
using helloworld;
using helloworld.util;
// namespace helloworld
// {
//     class Program
//     {
//         static void Main()
//         {
Console.WriteLine("Hello, World!");
Messenger messenger = new WhatsAppMessager();
Console.WriteLine(messenger.GetMessage());
Utility utility = new();
Console.WriteLine(utility.Add(12,13));
//         }
//     }
// }
