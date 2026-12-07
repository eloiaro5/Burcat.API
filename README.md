# Burcat.API
Communication API for the Burcat application.

Before exchanging API objects, initialize the protocol's built-in translations with
`BurcatTranslator.LoadDefaults()`, then call `InterfaceOptions.AddBurcatTranslations()`
to register the API's enumeration translations.

## Session authentication

Authenticate each protocol request with `Session.BuildHeader(session.Token)`
in its `BurcatDirectionalHead.AdditionalHeaders`. Do not add credentials to the global
`BurcatChat.Headers` collection. A connection can carry requests from different members;
logging in or looking up a session does not change the connection's identity.

Requests without a session header are anonymous. Supplied credentials must refer to an
existing, unexpired session belonging to a member who is not banned. Logout and bans
therefore take effect on subsequent requests without closing the shared connection.

Within a provider invocation, `InterfaceOptions.LocalSession.Value` contains the session
resolved from that request. The previous session and database context are restored when
the invocation ends, including when validation fails.

In the Burcat application, `ClientManager.Request(session)` and `Request(token)` attach
the credential automatically; `Request()` is anonymous. Shared stream operations remain
serialized by the protocol. Transactions belong to the initiating session and connection,
and sagas must preserve both the session header and transaction header on every step.

Every request attaches `Development.Application.BuildHeader(apiKey)` alongside
the session header, if a member is present. Missing or invalid API keys are rejected.
The key is stored only in the server's `ApplicationUsage`, excluded from protocol fields.

`Development.Authorization` combines the requested operation, resolved application and
member with the object's `SetUp` rules. Combined flags are evaluated by the object's
implementation. External applications
are denied access to classes without a `BurcatPermissionAttribute`, and its flags limit
which operations may be granted. Within that limit, anonymous domain permission allows
access. Otherwise the member must have domain permission and a matching `PermissionGrant`
for the application, entity class identity, and operation bits in `OpeartionLevel`.
The trusted Burcat key bypasses application grants and class caps, but not domain checks.
Every matching grant includes selection; create, modify, and delete require their
respective bits. A key without a session cannot exercise member-only permissions.

`InterfaceOptions.LocalApplication.Value` exposes the authenticated external application;
trusted Burcat requests do not have an external application record.
Transactions are bound to both the initiating session and application. Sagas must
preserve the API-key header as well as session and transaction headers.
Annotated instance actions are checked before invocation: selection and every operation
specified by `BurcatPermissionAttribute` must be authorized. Unannotated instance actions
are restricted to Burcat's trusted application and retain their own member-level checks.
Static actions bypass call-level checks. Returned `IInterfaceObject` values require
selection permission; denied values produce an unsuccessful result. Collections of
protected objects are filtered into unreferenced copies of the same protocol collection
type. Annotated read-only services explicitly authorize composite response data using
the authenticated session. Member selection includes its existing public protocol fields;
market entities remain restricted to the trusted application.

Message content removal uses a Modify grant and a separate content-deletion permission;
message entities remain undeletable. Removing associated media through a deletion saga
also requires the corresponding media Modify grant and the media creator's authorization.

Query actions return protocol objects directly. Query composition, pagination and
limiting are the action's responsibility; a null result remains successful.
