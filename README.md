# SpaceOptima_Api_Manufactor

## Overview

This project is an authentication system designed using the Clean Architecture approach. It incorporates Multi-Factor Authentication (MFA) and JSON Web Tokens (JWT) to ensure secure user authentication and authorization. The system is built to be scalable, maintainable, and testable by adhering to the principles of Clean Architecture.

## Features

- User Registration
- User Login
- Multi-Factor Authentication (MFA)
- JSON Web Token (JWT) generation and validation
- Secure password storage and management

## Clean Architecture

The Clean Architecture pattern divides the project into layers, each with a specific responsibility. This ensures a clear separation of concerns and makes the system more modular, testable, and maintainable. The primary layers in this project are:

1. **Domain Layer**: Contains the core business logic and entities. This layer is independent of any external frameworks or technologies.
2. **Application Layer**: Manages use cases and application-specific business rules. It orchestrates the flow of data between the domain and other layers.
3. **Infrastructure Layer**: Provides implementations for external services and frameworks, such as database access, third-party services, and other external 
dependencies.
4. **Persistance Layer**: Handles interactions with the database. It manages database connections,ensuring data consistency and integrity. This layer isolates database logic from the rest of the application, enhancing modularity and maintainability.
5. **Presentation Layer**: Handles user interactions and external interfaces. This includes controllers, APIs, and user interfaces.

## Technologies Used

- **Programming Language**: C#
- **Frameworks**: .NET
- **Database**: SQL Server
- **Authentication**: JSON Web Tokens (JWT) for secure token-based authentication
- **Multi-Factor Authentication (MFA)**: Implemented using Google Authenticator

## Domain Layer


### Entities
In the Domain Layer we defined our entities but before we dive in what is an entity ?
An entity is an object that has a unique identifier like an ID. So to ensure that we implemented an abstract class called entity to make it possible 

```c#
public abstract class Entity : IEquatable<Entity>
{
    /*
     The IEquatable<T> interface is used by generic collection objects such
     as Dictionary<TKey,TValue>, List<T>, and LinkedList<T> when testing for 
     equality in such methods as Contains, IndexOf, LastIndexOf, and Remove.
     It should be implemented for any object that might be stored in a generic
     collection.
     */

    protected Entity(Guid id)
    {
        Id = id;    
    }
    public Guid Id { get; private init; }
    
    public override bool Equals(object? obj)
    {
        if(obj == null) return false;
        if(obj.GetType() != GetType()) return false;
        if(obj is not Entity entity ) return false;
        return entity.Id == Id;

    }
    public override int GetHashCode()
    {
        return Id.GetHashCode()* 56;
    }
    public bool Equals(Entity? other)
    {
        if(other is null) return false;
        if(other.GetType() != GetType()) return false;
        return other.Id == Id;
    }
    /*
     * here we are implementing the static oporetor equal == and not equals !=
     */
    public static bool operator==(Entity? first, Entity? second)
    {
        return first is not null && second is not null && first.Equals(second);
    }
    public static bool operator !=(Entity? first, Entity? second)
    {
        return !(first == second);
    }
}

```

After we implemented our entity class we can create a class called User in our case and make it extend from it 

```c#

 public class User :Entity
 {
 

     public User() : base(Guid.Empty) { }

     public void UpdateInformation(Username username,Email email,Password password,MultiFactorAuthentifiacation multiFactorAuthentifiacation)
     {
         Username = username;
         Email = email;
         Password = password;
         MultiFactorAuthentifiacation = multiFactorAuthentifiacation;
     }
     public void SetUserSecret(UserSecretTFA userSecretTfa)
     {
         UserSecretTFA = userSecretTfa;
     }
     public void UpdateRefershTokenProperty(RefreshToken refreshToken , RefreshTokenExpiry refreshTokenExpiry)
     {
    
         RefreshToken = refreshToken;
         RefreshTokenExpiry = refreshTokenExpiry;    
     }
 
     public User(Guid id,Username username, Email email, RefreshToken refreshToken, Password password, RefreshTokenExpiry refreshTokenExpiry, Status status, UserSecretTFA userSecretTFA, MultiFactorAuthentifiacation multiFactorAuthentifiacation):base(id)
     {
         Username = username;
         Email = email;
         RefreshToken = refreshToken;
         Password = password;
         RefreshTokenExpiry = refreshTokenExpiry;
         Status = status;
         UserSecretTFA = userSecretTFA;
         MultiFactorAuthentifiacation = multiFactorAuthentifiacation;
     }

     public Username? Username { get; private set; }
     public Email ? Email { get; private set; }
     public RefreshToken? RefreshToken { get; private set; }
     public Password? Password { get; private set; }
     
     public RefreshTokenExpiry? RefreshTokenExpiry { get; private set; }
     public Status? Status { get;   private set; }
    
     public UserSecretTFA? UserSecretTFA { get; private set; }
     public MultiFactorAuthentifiacation? MultiFactorAuthentifiacation { get;  private set; }

 }


```

### Value Objects

As you can notice that our attributes in the User class do not have primitive types(string, int, bool, etc...).
We used a concept called Value Object, it assures that we won't be obsessed with primitives or depend on them too much (primitve obsessions), also it helps us to validate the inputs we send through our request. First we made an abstract class called ValueObject to extend from it and then We're going to see Password Class to understand it even more

```c#
 public abstract class ValueObject : IEquatable<ValueObject>
 {
     /*
      * this abstract methode will be implemented by all the value objects inherting 
      * from  the value object base class and inside this method we will have to define 
      * what are the components that define this value object's sturctre 
      */
     public abstract IEnumerable<object> getAtomicValues();

     /*
      * ValuesAreEqual is a private method that takes another value object as
      * a parameter and compares the atomic values of the current object with
      * those of the other object.
        It uses the SequenceEqual method to check if the sequences returned by
        getAtomicValues are equal. SequenceEqual is a method provided by LINQ
        that checks if two sequences are equal by comparing their elements in order.

         IMPORTANT : those methodes are for enforcing our ValueObject to be equal 
      */
     private bool ValuesAreEqual(ValueObject other)
     {
         return getAtomicValues().SequenceEqual(other.getAtomicValues());
     }
     public override bool Equals(object? obj)
     {
         return obj is ValueObject other && ValuesAreEqual(other);
     }
     public override int GetHashCode()
     {
         return getAtomicValues().Aggregate(default(int),HashCode.Combine);
         /*Agregate method form LINQ return the final accumilated value */
     }

     public bool Equals(ValueObject? other)
     {
         return other is not null && ValuesAreEqual(other);
     }
     /*for the implementation of the ValueObject will be on the Folder named ValueObjects*/
 }


```

```c#
 public sealed class Password : ValueObject
 {
     public override IEnumerable<object> getAtomicValues()
     {
         yield return Value;
     }
     private Password(string value)
     {

         Value = value;
     }

     private Password()
     {

     }

     public string Value { get; }
     public const int MIN_LENGHT = 6;
     public static Result<Password> Create(string value)
     {
         if (string.IsNullOrWhiteSpace(value))
         {
             return Result.Fail<Password>(new Error("Password.Empty "));
         }
         if (value.Length < MIN_LENGHT)
         {
             return Result.Fail<Password>(new Error("Password is Too Short"));
         }
         if (!value.Any(ch => !char.IsLetterOrDigit(ch)))
         {
             return Result.Fail<Password>(new Error("Password must have at least one special Caractere "));
         }


         return new Password(value);
     }

 }


```

### Repositories

In the domain layer we can define our interfaces that are related to our entities because in the Domain Layer we define everything related to the entities but we won't implement anything it's just an abstraction (Interfaces, Abstract Classes)

### Errors

As we said before anything related to an entity we define it in this layer and of course we have errors related to validations of our value objects or attributes in an entity or errors related to the repositories in case of invalid credentials or user not found errors.

### Summary 

If We go through this layer we can notice that everything defined here (classes, interfaces) are related to the entites as they are the heart of this layer and of course this layer DO NOT reference any other layer as this layer is dependent of any other layer.

## Application Layer 

The Application Layer manages use cases and application-specific business rules. It orchestrates the flow of data between the domain and other layers, ensuring that business logic is executed correctly. This layer defines the operations the software performs and handles application workflows, making it easier to maintain and test the system's core functionality.

### CQRS 

For our buisness logic we used the CQRS(Command, Query, Responsability, Segregation) pattern. 
Commands are everything related to writing in database when we change data or add it or delete it.
Queries are related to reading from the database when we fetch data and it won't change.
In this project we used a package called mediatoR to implement this pattern.

#### MediatoR

in this package it already have plenty of classes that we're going to use and in our project we used two classes we need to extend from in order to make this pattern work, IRequest class and IRequestHandler class and also we made our own abstractions to make it more clear but it's not necessary you can implement IRequest and IRequestHandler without these abstractions.
We have ICommand and ICommandHandler for the commands and IQuery and IQueryHandler for the queries

```c#

//  this interface reperesent a commande that dosen t return a value!!
    public interface ICommand:IRequest
    {

    }
//  this interface reperesent a commande that dose return a value of type TResponse!!
    public interface ICommand<TResponse>:IRequest<ErrorOr<TResponse>>
    {

    }


```

```c#

/*
 * this is going to be a generic interface  accepting a TCommand argument 
 * it s going to have one methode inside Handel that have a The command and 
 * The cancelationToken because it is an async method 
 * this interface is a great opportionty to make all our command to return 
 * a uniform type so we make them return the Result     
 * also TCommand should be an implemention on ICommand Interface 
 */

public interface ICommandHandler<TCommand> :IRequestHandler<TCommand> where TCommand :ICommand
{
    /* Task<Result> Handel(TCommand command, CancellationToken cancellationToken);this methode is already been taken care by IRequestHandler*/
}

public interface ICommandHandler<TCommand,TResponse> : IRequestHandler<TCommand, ErrorOr<TResponse>> where TCommand : ICommand<TResponse>
{
  /*  Task<Result<TResponse>> Handel(TCommand command, CancellationToken cancellationToken); this methode is already been taken care by IRequestHandler*/

}

```

In these classes we can observe that when we're going to get a response with a specific type we need to put in the IRequest like the code above for example:
```c#

public interface ICommand<TResponse>:IRequest<ErrorOr<TResponse>>

```
Here we can see that this specific Request can return an ErrorOr&lt;TResponse&gt; type where the TResponse is a type we're going to specify later in the implementation and the same goes for the IQuery as well

Now let's take for example CreateUserCommand and CreateUserCommandHandler to understand better how this works 

```c#
public sealed record CreateUserCommand(
    string  Username,
    string Email,
    string Password,
    bool MultiFactorAuthentifiacation,
    UserStatus Status
    ):ICommand<User>;

```
As we can see our record CreateUserCommand extends from ICommand and returns a user 

**_NOTE:_** ICommand extends from IRequest as we mentioned so ICommand&lt;User&gt; is the same as IRequest&lt;ErrorOr&lt;User&gt;&gt;


```c#

 public class CreateUserCommandHandler : ICommandHandler<CreateUserCommand, User>
 {
     private readonly IUnitOfWork _unitOfWork;
     private readonly IJwtProvider _jwtProvider;
     public CreateUserCommandHandler(IUnitOfWork unitOfWork, IJwtProvider jwtProvider)
     {
         _unitOfWork = unitOfWork;
         _jwtProvider = jwtProvider;
     }
     public async Task<ErrorOr<User>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
     {

         if (request.Email == null)
         {
             return Errors.User.DuplicateEmail;
         }


         Result<Username> usernameResult = Username.Create(request.Username);
         Result<Status> statusResult = Status.Create(request.Status);
         Result<Domain.ValueObjects.RefreshToken> refreshTokenResult = Domain.ValueObjects.RefreshToken.Create(_jwtProvider.GenerateRefreshToken());
         Result<RefreshTokenExpiry> refreshTokenExpiryResult = RefreshTokenExpiry.Create(DateTime.UtcNow.AddDays(1));
         Result<Password> passwordResult = Password.Create(request.Password);
         Result<Email> emailResult = Email.Create(request.Email);
         Result<UserSecretTFA> userSecretTFAResult = UserSecretTFA.Create(_jwtProvider.GenerateRefreshToken());
         Result<MultiFactorAuthentifiacation> multiFactorAuthentificationResult = MultiFactorAuthentifiacation.Create(request.MultiFactorAuthentifiacation);
         Result passwordVerif = passwordResult.ToResult();
         Result emailVerif = emailResult.ToResult();

         if (emailVerif.IsFailed)
         {
             return Errors.User.InvalidEmail;
         }

         if (passwordVerif.IsFailed)
         {
             return Errors.User.PasswordError;
         }

         if (!await _unitOfWork.Users.IsEmailUniqueAsync(emailResult.Value, cancellationToken))
         {
             return Errors.User.DuplicateEmail;
         }


         Result<Password> passwordResultCrypted = Password.Create(BCrypt.Net.BCrypt.EnhancedHashPassword(request.Password));

         User user = new User(
                            Guid.NewGuid(),
                            usernameResult.Value,
                            emailResult.Value,
                            refreshTokenResult.Value,
                            passwordResultCrypted.Value,
                            refreshTokenExpiryResult.Value,
                            statusResult.Value,
                            userSecretTFAResult.Value,
                            multiFactorAuthentificationResult.Value
                        );

         _unitOfWork.Users.Add(user, cancellationToken);
         await _unitOfWork.CompleteAsync();

         return user;

     }
 }


```

In the CreateUserCommandHandler Class we can observe that it extends from ICommandHandler&lt;CreateUserCommand, User&gt; and in the implementation of the Handle method we can see that it needs to return ErrorOr&lt;User&gt; otherwise the compiler will give you an error

**_NOTE_:** ICommandHandler extends from IRequestHandler as we mentioned so ICommandHandler&lt;CreateUserCommand, User&gt; is the same as IRequestHandler&lt;CreateUserCommand, ErrorOr&lt;User&gt;&gt;


Now with these classes and the implementation of our buisness logic in the Handle method everything is set up afterwards we will see how we'll call the mediator and work with it in the presentation layer (Our api)

### Summary

The Application Layer manages use cases and business rules, orchestrating data flow between the domain and other layers. It uses the CQRS (Command Query Responsibility Segregation) pattern to separate read and write operations, improving scalability and maintainability. The Mediator pattern is employed to handle requests and responses, decoupling the sender and receiver and promoting cleaner code architecture.

**_Note_:** The implementation of the interfaces that we used (IJwtProvider, IUnitOfWork) in our example are not implmented in this layer. They are implemented in the Infrastructure Layer this way the Application Layer stays independent of any external services for more clarity and testing purposes that's why we seperate our layers


## Infrastructure Layer

The Infrastructure Layer provides implementations for external services and frameworks, such as messaging, logging, and external API integrations. It supports other layers by handling technical details and dependencies, ensuring that core business logic remains unaffected by infrastructure changes. This layer includes external API clients and other services essential for the application's operation.

## Persistence Layer

The Persistence Layer manages database interactions, providing an abstraction for CRUD operations. It handles database connections, query execution, and data mapping, ensuring data consistency and integrity. This layer isolates database logic from the rest of the application, enhancing modularity and maintainability.

## Presentation Layer

The Presentation Layer (API) handles user interactions and external communication. It exposes endpoints for client applications, processes incoming requests, and returns appropriate responses. This layer translates user actions into application tasks and ensures a clear separation between the user interface and business logic, promoting a clean and maintainable codebase.

### Controllers

Controllers act as intermediaries between the user interface and the application logic. They handle incoming HTTP requests, process input, invoke business logic, and return appropriate HTTP responses, ensuring smooth communication between clients and the server.

We will take UsersController as an example to dive a little bit how things work

```c#
 [Route("api/Users")]
 public class UsersController(ISender sender) : ApiController
 {

     ISender Sender = sender;

     [HttpPost]
     [ProducesResponseType(typeof(UserDTO), 200)]
     [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
     [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
     public async Task<IActionResult> RegisterUser(CreateUserCommand request, CancellationToken cancellationToken)
     {
         ErrorOr.ErrorOr<User> result = await Sender.Send(request, cancellationToken);
         //var userDTO = Mapper.Map<UserDTO>(result);
         return result.Match(
             result => Ok(UserMappingDTO(result)),
             errors => Problem(errors));
     }
     [HttpPut]
     [ProducesResponseType(typeof(UserDTO), 200)]
     [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
     [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
     public async Task<IActionResult> UpdateUser(UpdateUserCommand request, CancellationToken cancellationToken)
     {

         ErrorOr.ErrorOr<User> result = await Sender.Send(request, cancellationToken);
         return result.Match(
             result => Ok(UserMappingDTO(result)),
             errors => Problem(errors));
     }
     [HttpDelete]
     [ProducesResponseType(typeof(bool), 200)]
     [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
     public async Task<IActionResult> DeleteUser(DeleteUserCommand request, CancellationToken cancellationToken)
     {

         ErrorOr.ErrorOr<bool> result = await Sender.Send(request, cancellationToken);
         return result.Match(
             result => Ok(result),
             errors => Problem(errors));
     }
     [Authorize]
     [HttpGet]
     [ProducesResponseType(typeof(UserDTO), 200)]
     [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
     [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
     public async Task<IActionResult> GetUserByID(FindUserByIdQuery qurey, CancellationToken cancellationToken)
     {

         ErrorOr.ErrorOr<User> result = await Sender.Send(qurey, cancellationToken);
         return result.Match(
             result => Ok(UserMappingDTO(result)),
             errors => Problem(errors));

     }

     [HttpPost("UserLogin")]
     [ProducesResponseType(typeof(LoginResponse), 200)]
     [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
     public async Task<IActionResult> LoginUser(LoginRequest request, CancellationToken cancellationToken)
     {
         LoginCommand command = new LoginCommand(request.email, request.password);
         ErrorOr.ErrorOr<LoginResponse> result = await Sender.Send(command, cancellationToken);
         return result.Match(
             result => Ok(result),
             errors => Problem(errors));
     }
     [HttpPost("RefershToken")]
     [ProducesResponseType(typeof(LoginResponse), 200)]
     [ProducesResponseType(typeof(ProblemDetails), 400)]
     public async Task<IActionResult> GenerateJWTFromRefershToken(RefreshTokenCommand request, CancellationToken cancellationToken)
     {

         ErrorOr.ErrorOr<LoginResponse> result = await Sender.Send(request, cancellationToken);
         return result.Match(
             result => Ok(result),
             errors => Problem(errors));

     }
     [HttpPost("GenerateQrCodeUri")]
     [ProducesResponseType(typeof(string), 200)]
     [ProducesResponseType(typeof(ProblemDetails), 400)]
     public async Task<IActionResult> GenerateQrCodeUri(EnableMfaCommand request, CancellationToken cancellationToken)
     {

         ErrorOr.ErrorOr<string> result = await Sender.Send(request, cancellationToken);
         return result.Match(
             result => Ok(result),
             errors => Problem(errors));

     }
     [HttpPost("LoginMfa")]
     [ProducesResponseType(typeof(LoginResponse), 200)]
     [ProducesResponseType(typeof(ProblemDetails), 400)]
     public async Task<IActionResult> LoginMfa(LoginMfaCommand request, CancellationToken cancellationToken)
     {

         ErrorOr.ErrorOr<LoginResponse> result = await Sender.Send(request, cancellationToken);
         return result.Match(
             result => Ok(result),
             errors => Problem(errors));

     }


     private static UserDTO UserMappingDTO(User user)
     {
         return new UserDTO(user.Id, user.Username.Value, user.Email.Value, user.RefreshToken.Value, user.Password.Value, user.RefreshTokenExpiry.Value, user.Status.Value, user.UserSecretTFA.Value, user.MultiFactorAuthentifiacation.IsEnabled);
     }

 }


```
As we can see, our controller is much clearer and has much less code compared to controllers not implementing the CQRS and Mediator patterns. These patterns help write cleaner and more readable code, benefiting not only this layer but also the other layers of the application.

For example if we take the Register method we pass in the parameters of the function the CreateCommandUser that we used in the application layer, this way when we use the Sender MediatoR will know which Handle method that needs to be executed through the request/command that we passed in Sender.send method

**_Note_:** ISender is the same as IMediator but with less functionalities and in this example we don't need to use all of the Mediator functions but in the future when we need all of them we must inject IMediator interface instead of ISender.

### DTOs

Data Transfer Objects (DTOs) are simple objects used to transfer data between different parts of an application. They encapsulate data without any business logic, ensuring efficient and secure communication by minimizing the amount of information shared between layers or services.

Also we can use them to return only the values that needs to be returned for security measures.
For example our User class has many attributes like Password, UserSecretTFA. If we return any sensitive data we're going to make it easy for anyone to access these data even if they're encrypted or hashed. So DTOs are goods in these types of scenarios 

**_NOTE_:** In this example our UserDTO has fields like Password and UserSecretTFA, this is only an example so DO NOT return any type of sensitive data in the DTO.


## Conclusion

This project showcases a robust authentication system designed with Clean Architecture principles. Featuring Multi-Factor Authentication (MFA) and JSON Web Tokens (JWT), it ensures secure user authentication. Implementing the Unit of Work and Repository patterns enhances data access and management, promoting scalability and maintainability. Additionally, the use of CQRS and Mediator patterns facilitates clear separation of concerns and improves code readability across layers. This architecture not only meets current requirements but also establishes a solid foundation for future enhancements and scalability.
