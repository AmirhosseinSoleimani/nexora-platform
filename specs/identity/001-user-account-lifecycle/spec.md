# ID-001: User Account Lifecycle

**Status:** Domain Implemented; Application Pending  
**Module:** Identity  
**Aggregate Root:** UserAccount

## 1. Business Context

UserAccount represents a global user identity in Nexora.

The same account may participate in multiple organizations.

Organization membership and organizational roles are managed by the Organization module.

## 2. Account States

- PendingVerification
- Active
- Disabled

## 3. Business Rules

- ID-BR-001: New accounts start in PendingVerification.
- ID-BR-002: Only pending accounts can become verified.
- ID-BR-003: Email verification activates the account.
- ID-BR-004: Active accounts must have EmailVerifiedAt.
- ID-BR-005: Only Active accounts can be disabled.
- ID-BR-006: Only Disabled accounts can be reactivated.
- ID-BR-007: Reactivation preserves EmailVerifiedAt.
- ID-BR-008: Account identity remains unchanged during transitions.
- ID-BR-009: UserAccount may exist without a password credential.
- ID-BR-010: Password login eligibility requires an Active account with an existing credential.
- ID-BR-011: Disabling an account blocks password login eligibility.
- ID-BR-012: Reactivation does not automatically reactivate revoked authentication sessions.

## 4. State Transitions

PendingVerification → Active: MarkEmailAsVerified

Active → Disabled: Disable

Disabled → Active: Reactivate

All other transitions are forbidden.

## 5. Aggregate Composition

UserAccount owns:

- CurrentEmailChangeRequest: Child Entity
- PasswordCredential: Optional Value Object

AuthenticationSession is an independent Aggregate Root.

UserAccount does not expose a Sessions collection.

## 6. Aggregate Responsibilities

- Maintain user identity and account status.
- Control email verification state.
- Control account disabling and reactivation.
- Manage the current pending email change request.
- Manage the current password credential.
- Enforce password login eligibility rules.

## 7. Out of Scope

- Authentication challenge verification.
- Password hashing and verification.
- Session persistence and revocation orchestration.
- Organization membership.
- Database uniqueness constraints.
- Authorization of administrative operations.

## 8. Related Specifications

- ID-002: Email Change
- ID-003: Authentication Session
- ID-004: Refresh Token Rotation
- ID-005: Password Credentials