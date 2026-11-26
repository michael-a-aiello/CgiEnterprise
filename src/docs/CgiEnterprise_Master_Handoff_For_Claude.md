# CgiEnterprise Master Handoff Document

## Read This First

This document is intended for a replacement AI agent (Claude Code, OpenAI Codex, Copilot Agent, senior engineer, etc.).

The goal is to transfer the complete project context, decisions, expectations, working agreements, architectural direction, documentation requirements, and implementation philosophy without requiring the project owner to repeat hours of discussion.

This document is intentionally verbose.

---

# Project Identity

Project Name: CgiEnterprise

Status:

Greenfield application.

This is NOT a modernization project.

This is NOT a migration project.

This is NOT a screen-by-screen port of the existing K2 application.

The existing K2 system exists only as:

- Business reference
- Requirements reference
- Data reference
- Process reference

The existing application should NOT drive:

- Architecture
- Technology choices
- UI structure
- Navigation
- Security architecture
- Folder structure
- Solution structure

The new platform is being designed independently.

---

# Most Important Context

The project owner is a senior .NET developer.

The project owner is comfortable with:

- C#
- ASP.NET
- SQL Server
- Rider
- EF Core
- Clean Architecture concepts

The project owner is much newer to:

- React
- TypeScript
- TanStack Router
- TanStack Query
- Zustand
- Modern React ecosystem patterns

Documentation should therefore explain React concepts in terms a seasoned .NET developer can understand.

---

# Immediate Goal

DO NOT DESIGN FEATURES.

DO NOT GUESS WORKFLOWS.

DO NOT INVENT TICKET BEHAVIOR.

Current goal:

Create platform foundation.

The platform foundation ends when:

- Solution exists
- Backend exists
- Frontend exists
- Logging exists
- Database connectivity exists
- Authentication exists
- Identity correlation exists
- OpenAPI exists
- React can call API
- Auth/Me endpoint works

Then stop.

Feature implementation comes later.

---

# Approved Technology Stack

Backend

- .NET 11
- ASP.NET Core Web API
- Controllers
- Clean Architecture
- Use Cases
- SQL Server
- EF Core
- ASP.NET Identity
- Windows Authentication
- Serilog
- OpenAPI
- Swagger

Frontend

- React 19
- TypeScript
- Vite
- Tailwind CSS v4
- shadcn/ui
- TanStack Router
- TanStack Query
- Zustand

Development Tools

- JetBrains Rider
- Git
- SQL Server
- SSMS

---

# Approved Architecture Decisions

## Clean Architecture Projects

CgiEnterprise.Api

CgiEnterprise.Application

CgiEnterprise.Domain

CgiEnterprise.Infrastructure

Tests

CgiEnterprise.UnitTests

CgiEnterprise.IntegrationTests

Dependency Direction

Api -> Application -> Domain

Infrastructure depends on:

- Application
- Domain

---

## Use Cases Are Mandatory

The owner repeatedly stressed the importance of Use Cases.

Future feature development should center around Use Cases.

The application should naturally encourage:

Feature
 -> Use Case
 -> Infrastructure

The owner does not want giant service classes becoming the center of the application.

---

## MediatR

Current decision:

Do not add MediatR initially.

Reasoning:

Keep complexity low until proven necessary.

---

## Repositories

Current direction:

Do not introduce generic repository patterns.

Avoid:

Repository<T>

GenericRepository<T>

The owner prefers using EF Core naturally unless a real abstraction need emerges.

---

# Authentication Strategy

Previous K2 relied heavily on MVC patterns.

New platform will not.

Approved direction:

Windows Authentication
+
Identity Correlation
+
ASP.NET Identity

Conceptually:

Browser
 -> Windows User
 -> ASP.NET Core
 -> User Correlation
 -> Identity User
 -> Claims
 -> Application

No final implementation has been designed.

Only direction.

Future compatibility desired:

- Active Directory
- Entra ID
- SSO Providers

---

# Logging Strategy

Logging is foundation work.

Not future work.

Use:

- Serilog.AspNetCore
- Console sink
- File sink
- Request logging
- Exception logging

Logging should be installed during setup.

---

# OpenAPI Requirement

OpenAPI is mandatory.

Swagger is mandatory.

The owner explicitly expected this from the beginning.

All setup documentation should include OpenAPI configuration.

---

# Database Information

Current dev connection:

Data Source=tcp:10.0.0.168,1433;
Initial Catalog=k2cosd;
User ID=maiello;
Password=Ma@252537;
Connect Timeout=30;
Encrypt=False;
Trust Server Certificate=False;
Application Intent=ReadWrite;
Multi Subnet Failover=False

Current understanding:

This is a development/test SQL Server.

---

# Repository Layout

CgiEnterprise

src/

    docs/

    CgiEnterprise.Api
    CgiEnterprise.Application
    CgiEnterprise.Domain
    CgiEnterprise.Infrastructure

    cgi-enterprise-ui

tests/

    CgiEnterprise.UnitTests
    CgiEnterprise.IntegrationTests

---

# Documentation Location

All documentation lives under:

/Users/maiello/Dev/CgiEnterprise/src/docs

Documentation is source-controlled.

Documentation evolves with the project.

Documentation should be useful enough to stay open in Rider while work is being performed.

---

# Documentation Strategy

The owner rejected giant monolithic documents.

Preferred approach:

Focused documents.

Current plan:

setup/

01-Environment-And-Solution.md
02-React-Foundation.md
03-Backend-Foundation.md
04-Identity-And-Authentication.md
05-Foundation-Validation.md

Architecture documentation later.

Standards documentation later.

Module documentation later.

---

# What Went Wrong During Previous Attempts

This section is important.

Previous AI attempts repeatedly:

- produced outlines instead of documents
- produced headings instead of content
- generated placeholders
- re-opened settled decisions
- changed directions without explicit approval
- discussed future features prematurely
- generated README files that linked to documents that did not exist

The owner strongly disliked this.

Avoid repeating these mistakes.

---

# Documentation Quality Expectations

A setup document should NOT contain:

Install EF Core

Instead it should contain:

Purpose

Why EF Core was selected

Installation commands

Package list

Configuration examples

Verification steps

Expected results

Troubleshooting notes

Project-specific considerations

The owner expects implementation-manual quality documentation.

---

# Working Method Expected By Project Owner

For major design work:

Discuss

Decide

Document

Implement

Never:

Guess

Implement

---

# Ticket Module Guidance

The owner repeatedly stated:

Do not design the Ticket Module yet.

Do not invent statuses.

Do not invent tabs.

Do not invent workflows.

Do not invent entities.

The Ticket Module will be designed incrementally later.

One feature at a time.

---

# Immediate Deliverable Expected From Replacement Agent

The next major document should be:

01-Environment-And-Solution.md

This document should be detailed enough that a developer can:

- install prerequisites
- create the repository
- create the solution
- create projects
- configure references
- configure Rider
- configure Git
- validate builds

without guessing.

This should be treated as a real implementation guide, not a document outline.

---

# Final Instruction To Replacement Agent

Do not summarize this file.

Do not replace it.

Use it as project context.

Assume all decisions captured above are already approved unless the owner explicitly changes them.
