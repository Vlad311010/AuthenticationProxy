# Authentication and Authorization Proxy

An authentication and authorization proxy built with ASP.NET Core and YARP, providing a centralized security layer between clients and backend services.

The proxy acts as an entry point for incoming requests, handling client authentication, authorization, and identity propagation. It validates client JWT access tokens, enforces authorization policies, and performs token exchange by issuing short-lived internal JWTs containing trusted user identity and relevant claims.

The generated internal tokens are forwarded to the target Business API, which validates them before processing requests. This separates authentication and authorization concerns from business logic, minimizing the changes required in existing backend services.

The solution uses symmetric signing for client-to-proxy authentication and asymmetric cryptography (RSA/RS256) for proxy-to-backend authentication, with separate issuers, audiences, and signing keys.

## Features

- **Reverse proxy** — forwarding incoming HTTP requests to configured backend services using YARP.
- **JWT authentication** — validating client access tokens before processing requests.
- **Token exchange** — generating short-lived internal JWTs based on validated client identity.
- **Policy-based authorization** — controlling access to proxy routes using authentication and authorization policies.
- **Session management** — managing user sessions, including expiration and revocation, with support for multiple concurrent sessions per user.
- **Refresh token rotation** — issuing new refresh tokens while invalidating previously used tokens.
- **Identity propagation** — transferring trusted user identity and relevant claims to backend services through internal JWTs.
- **Asymmetric token security** — using RSA-based RS256 signing and validation for internal JWTs.
- **Key separation** — maintaining separate signing keys, issuers, and audiences for client and internal tokens.

## Technologies

- **.NET / ASP.NET Core** — application framework, authentication, authorization, dependency injection, and middleware.
- **YARP (Yet Another Reverse Proxy)** — reverse proxy and HTTP request forwarding.
- **JWT Bearer Authentication** — client access token validation.
- **RS256 / RSA** — asymmetric cryptographic signing and validation of internal JWTs.
- **Entity Framework Core** — object-relational mapping and database access.
- **SQLite** — persistent storage for user and session-related data.
- **REST API** — HTTP-based communication with clients and backend services.

## Authentication and Authorization

The solution implements a centralized authentication and authorization flow between clients and backend services.

Client requests are authenticated using JWT Bearer tokens signed with a symmetric key. The proxy validates the token, establishes a trusted identity based on its claims, and evaluates the applicable authorization policies.

For authorized requests, the proxy performs token exchange by generating a short-lived internal JWT containing the validated user identity and relevant claims. The internal token is then forwarded to the target Business API.

The Business API independently validates the internal token and uses its claims as the trusted identity context. It remains responsible for enforcing business rules and resource-level authorization, such as checking whether a user has access to a particular resource.

Client and internal tokens use separate issuers, audiences, signing keys, and configurable lifetimes, providing isolation between external authentication and internal service communication.

## Token and Session Management

The application provides session-based authentication with support for multiple concurrent user sessions, session expiration, revocation, and refresh token rotation.

Session management is handled by the `AuthenticationController` and `AuthenticationService`, which provide the following operations:

- **Login** — authenticates a user and creates a new session with an associated refresh token.
- **Refresh** — validates the refresh token and issues new tokens for the existing session, rotating the refresh token.
- **Logout** — revokes the current session and its associated refresh token.

Each successful explicit login creates a new session. This allows users to authenticate from multiple devices or browsers without interrupting their existing sessions.

Refresh tokens are associated with individual sessions and stored in hashed form. Rotation invalidates the previously used refresh token when a new one is issued. Each session maintains its own authentication lifecycle independently.

Session and refresh token data is persisted in an SQLite database using Entity Framework Core.

## Architecture

The application acts as an intermediary between clients and backend services, providing centralized authentication and authorization.

The proxy validates client access tokens, evaluates authorization policies, generates short-lived internal JWTs, and forwards authorized requests to the configured backend services.

Authentication and session operations, including login, refresh, logout, session creation, and revocation, are handled by the internal authentication services.

The Business API independently validates internal JWTs received from the proxy and remains responsible for its business logic and resource-level authorization. It does not need to implement the original client authentication or session management mechanisms.

The proxy is designed to be generic and configurable, allowing it to serve as an authentication and authorization layer for different backend services without requiring significant changes to their existing implementations.

## Configuration

Application settings are configured through `appsettings.json`.

The main configuration sections include:

- **ConnectionStrings** — database connection settings.
- **Jwt** — client access token validation and lifetime settings.
- **InternalJwt** — internal JWT issuer, audience, signing key, and lifetime settings.
- **Session** — session and refresh token lifetime settings.
- **Cors** — allowed client origins.
- **ReverseProxy** — YARP route and cluster configuration.

Example configuration:

```json
{
  "ConnectionStrings": {
    "Users": "connectionString"
  },
  "Jwt": {
    "Issuer": "issuer",
    "Audience": "audience",
    "SecretKey": "key",
    "Lifetime": "00:15:00"
  },
  "InternalJwt": {
    "Issuer": "internal-issuer",
    "Audience": "internal-audience",    
    "Lifetime": "00:02:00"
  },
  "Session": {
    "SessionLifetime": "30.00:00:00",
    "RefreshTokenLifetime": "7.00:00:00"
  },
  "Cors": {
    "AllowedOrigins": [
      "http://localhost:5173"
    ]
  }
}
```

The `Jwt` section defines the parameters used for client access token validation, including the symmetric signing key. The `InternalJwt` section defines the parameters for internally generated tokens, signed using an RSA private key. The corresponding public key is used by the Business API for validation.

The `Session` section controls session and refresh token expiration. The `Cors` section defines the origins permitted to communicate with the proxy.

Reverse proxy routing settings are configured separately through the YARP configuration section.

## Getting Started

### Prerequisites

- **.NET 10**
- **ASP.NET Core**
- **Entity Framework Core**
- **SQLite**
- **REST API**

### Database Setup

The application uses SQLite with Entity Framework Core for persistent storage of user and session-related data.

Apply the Entity Framework Core migrations to create or update the database:

```bash
dotnet ef database update --project Infrastructure --startup-project Api
```

### RSA Key Generation

Generate an RSA private/public key pair for internal JWT signing and validation (each key should be placed inside statup project directory):

```
mkdir -p keys

# Generate a 3072-bit RSA private key
openssl genrsa -out internal-private-key.pem 3072

# Extract the corresponding public key
openssl rsa -in internal-private-key.pem -pubout -out internal-public-key.pem
```

Configure the proxy to use internal-private-key.pem for signing internal JWTs and configure the Business API to use internal-public-key.pem for token validation.

### Running the Application

From the `Api` project:

```bash
dotnet run
```

The API will be available at:

`https://localhost:7143`

## Security

The proxy separates external client authentication from internal service authentication.

- Client access tokens are signed using a symmetric key and validated by the proxy.
- Internal JWTs are signed by the proxy using an RSA private key and independently validated by backend services using the corresponding public key.
- Client and internal tokens use separate issuers, audiences, signing keys, and configurable lifetimes.
- Internal tokens are generated for each authorized request and have a short configurable lifetime.
- Authorization policies are evaluated by the proxy before requests are forwarded.
- Backend services remain responsible for resource-level authorization and business access rules.
- Refresh tokens are stored in hashed form and associated with individual user sessions.
- Refresh token rotation invalidates previously used tokens.
- Backend services should only accept traffic from trusted proxy infrastructure, with network-level access restrictions complementing JWT validation.

This approach centralizes client authentication and route-level authorization while allowing backend services to remain independent of the client's authentication mechanism.

### Sample Client Application

A sample project demonstrating how to integrate with the Authentication and Authorization Proxy is available in the [GalleryViewer](https://github.com/Vlad311010/GalleryViewer) repository, on the `authentication` branch.

The sample application can be used to test the authentication flow and interact with backend services through the proxy.