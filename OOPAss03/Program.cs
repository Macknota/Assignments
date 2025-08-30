using OOPAss03.Question_02;
using OOPAss03.Question_03;
using System;
using System.Data;
using System.Net;
using System.Threading.Channels;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OOPAss03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01:

            //Q1 : b) To define a blueprint for a class

            //Q2 : b) protected

            //Q3 : b) No

            //Q4 : b) Yes, interfaces can inherit from multiple interfaces

            //Q5 : d) implements

            //Q6 : a) Yes

            //Q7 : b) No, all members are implicitly public

            //Q8 : a) To hide the interface members from outside access

            //Q9 : b) No, interfaces cannot have constructors

            //Q10 : c) By separating interface names with commas

            #endregion


            #region Question 01:


            //Define an interface named IShape with a property Area and
            //a method DisplayShapeInfo.Create two interfaces, ICircle and 
            //IRectangle, that inherit from IShape.
            //Implement these interfaces in classes Circle and Rectangle. 
            //Test your implementation by creating instances of both classes and displaying their shape information.

            Circle circle = new Circle(5);
            Console.WriteLine(circle.DisplayShapeInfo());
            Console.WriteLine("--------------------------------------");

            Rectangle rectangle = new Rectangle(4,3);
            Console.WriteLine(rectangle.DisplayShapeInfo());

            #endregion

            #region Question 02:
            //In this example, we start by defining the IAuthenticationService interface with two methods: AuthenticateUser and AuthorizeUser.The BasicAuthenticationService class implements this interface and provides the specific implementation for these methods.
            //In the BasicAuthenticationService class, the AuthenticateUser method compares the provided username and password with the stored credentials.It returns true if the user is authenticated and false otherwise.The AuthorizeUser method checks
            //if the user with the given username has the specified role.It returns true if the user is authorized and false otherwise.
            //In the Main method, we create an instance of the BasicAuthenticationService class and assign it to the authService variable of type IAuthenticationService.We then call the AuthenticateUser and AuthorizeUser methods using this interface reference.
            //This implementation allows you to switch the authentication service implementation easily by creating a new class that implements the IAuthenticationService interface and providing the desired logic for authentication and authorization.
            Console.WriteLine("-----------------------------------------------------------------------------------");


            BasicAuthenticationService Ser = new BasicAuthenticationService("adel" , "adel1234" , "admin");

            IAuthenticationService InterfaceRef = Ser;


            Console.WriteLine("AuthenticateUser method :");
            bool flag1 = InterfaceRef.AuthenticateUser("adel", "adel1234");
            Console.WriteLine(flag1);

            Console.WriteLine("AuthorizeUser method :");
            bool flag2 = InterfaceRef.AuthorizeUser("adel" ,"admin");
            Console.WriteLine(flag2);



            #endregion

            #region Question 03:

            //we define the INotificationService interface with a method SendNotification that takes a recipient and a message as parameters.
            //We then create three classes: EmailNotificationService, SmsNotificationService, and PushNotificationService, which implement the INotificationService interface.
            //In each implementation, we provide the logic to send notifications through the respective communication channel:
            //The EmailNotificationService class simulates sending an email by outputting a message to the console.
            //The SmsNotificationService class simulates sending an SMS by outputting a message to the console.
            //The PushNotificationService class simulates sending a push notification by outputting a message to the console.
            //In the Main method, we create instances of each notification service class and call the SendNotification method with sample recipient and message values.
            //This implementation allows you to easily switch between different notification channels by creating new classes that implement the INotificationService interface and provide the specific logic for each channel.

            Console.WriteLine("-----------------------------------------------------------------------------------");

            INotificationService Service;

            Service = new EmailNotificationService();
            Console.WriteLine(Service.SendNotification("Adel" , "Come to home Please!"));
            Console.WriteLine();
            Service = new SmsNotificationService();
            Console.WriteLine(Service.SendNotification("Dolla" , "Let's go Boy!"));
            Console.WriteLine();
            Service = new PushNotificationService();
            Console.WriteLine(Service.SendNotification("Magdy","Hello great man !"));
            Console.WriteLine("-----------------------------------------------------------------------------------");

            #endregion

        }
    }
}
