# Opret user – sekvensdiagrammer

## System Sekvens Diagram (systemet som sort boks)

```mermaid
sequenceDiagram
    actor Bruger
    participant System as :System

    Bruger->>System: createUser(username, password)
    alt gyldige data og ledigt brugernavn
        System-->>Bruger: user (id, username)
    else ugyldige data
        System-->>Bruger: fejl "Username/Password is required"
    else brugernavn taget
        System-->>Bruger: fejl "Username is already taken"
    end
```

## Sekvensdiagram med de interne dele

Forenklinger: `UC-->>HUS` står for det samlede HTTP-svar, som i virkeligheden sendes af ASP.NET-pipelinen.
I fejl-grenen fanges exception'en af `BusinessExceptionHandler`, ikke af controlleren.

```mermaid
sequenceDiagram
    actor Bruger
    participant Side as Blazor-side
    participant HUS as HttpUserService
    participant UC as UsersController
    participant US as UsersService
    participant Repo as UserFileRepository
    participant Fil as users.json

    Bruger->>Side: udfylder username/password og klikker "Opret"
    Side->>HUS: AddUserAsync(CreateUserDto)
    HUS->>UC: HTTP POST /users (JSON body)
    Note over HUS,UC: Netværksgrænse: Blazor-app → WebAPI

    UC->>US: CreateAsync(username, password)
    US->>US: ValidateCredentials()
    US->>Repo: GetMany()
    Repo->>Fil: læs
    Fil-->>Repo: users
    Repo-->>US: IQueryable<User>
    US->>US: EnsureUsernameIsAvailable()

    alt gyldig og ledig
        US->>Repo: AddAsync(user)
        Repo->>Fil: læs, sæt Id = maxId + 1, skriv
        Repo-->>US: User (med Id)
        US-->>UC: User
        UC->>UC: ToDto(user)
        UC-->>HUS: 201 Created + UserDto (JSON)
        HUS->>HUS: ReadOrThrowAsync<UserDto>()
        HUS-->>Side: UserDto
        Side-->>Bruger: viser oprettet user
    else ValidationException / ConflictException
        US-->>UC: kaster exception
        Note over UC: BusinessExceptionHandler oversætter exception
        UC-->>HUS: 400 / 409 + ProblemDetails (JSON)
        HUS->>HUS: ThrowIfErrorAsync()
        HUS-->>Side: kaster HttpRequestException(title)
        Side-->>Bruger: viser fejlbesked
    end
```
