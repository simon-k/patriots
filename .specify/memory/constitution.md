<!--
SYNC IMPACT REPORT
==================
Version Change: 1.1.0 → 1.1.1
Last Updated: 2025-11-24

Amendment Summary:
- PATCH version bump: Clarifications to backend technology constraints
- Corrected validation framework from "Shouldly" to "FluentValidation"
- Added explicit backend testing framework requirements (xUnit + Shouldly)

Modified Sections:
- Technology Constraints > Backend Standards: Fixed validation framework, added testing requirements

Templates Requiring Updates:
✅ plan-template.md - No changes needed
✅ spec-template.md - No changes needed
✅ tasks-template.md - No changes needed

Follow-up TODOs: None
-->

# Patriots Social Constitution

## Core Principles

### I. Clean Code & Maintainability

All code MUST follow clean code principles to ensure long-term maintainability and team collaboration.

**Requirements**:
- Code MUST be self-documenting with meaningful names for variables, methods, and classes
- Functions and methods MUST have a single, well-defined responsibility (Single Responsibility Principle)
- Code MUST be DRY (Don't Repeat Yourself) - extract common logic into reusable functions
- Complex logic MUST be broken down into smaller, understandable units
- Magic numbers and strings MUST be replaced with named constants
- Comments MUST explain "why" not "what" - the code itself should explain what it does

**Rationale**: Clean code reduces technical debt, accelerates onboarding of new developers, and minimizes bugs by making the codebase easier to understand and modify.

### II. Test Coverage (NON-NEGOTIABLE)

Good test coverage is mandatory across all layers of the application.

**Requirements**:
- Unit tests MUST cover all business logic with minimum 80% code coverage
- Integration tests MUST verify API contracts and database interactions
- Frontend components MUST have unit tests for logic and integration tests for user interactions
- Edge cases and error scenarios MUST be explicitly tested
- Tests MUST be written before or alongside implementation (Test-Driven Development encouraged)
- All tests MUST pass before code is merged to the main branch

**Rationale**: High test coverage ensures reliability, enables confident refactoring, catches regressions early, and serves as living documentation of expected behavior.

### III. Responsive Design

The user interface MUST provide an optimal experience across all device sizes, from mobile phones to large desktop displays.

**Requirements**:
- UI MUST be fully functional on mobile devices (minimum 320px width)
- UI MUST scale appropriately for tablet and desktop viewports
- Touch targets MUST be appropriately sized for mobile interaction (minimum 44x44px)
- Layouts MUST use flexible, responsive techniques (CSS Grid, Flexbox, Vue 3 responsive utilities)
- Media queries MUST be used to adapt layouts for different screen sizes
- Mobile-first approach SHOULD be followed when designing new features
- Testing MUST include validation on both mobile and desktop viewports

**Rationale**: Patriots fans access social media from various devices. A responsive design ensures all users have equal access and a quality experience regardless of their device.

### IV. Azure Cloud Compatibility

The application MUST be designed and deployed to run efficiently on Microsoft Azure cloud infrastructure.

**Requirements**:
- Backend MUST be containerized and deployable to Azure Container Apps or Azure App Service
- Database MUST use Azure CosmosDB with appropriate partition key strategies
- Authentication SHOULD integrate with Azure Active Directory B2C where applicable
- Application MUST follow Azure best practices for security, monitoring, and cost optimization
- Infrastructure MUST be defined as code (Bicep or ARM templates) for reproducible deployments
- Application MUST use Azure-native services for logging (Application Insights) and monitoring
- Secrets MUST be stored in Azure Key Vault, never in code or configuration files

**Rationale**: Azure provides robust, scalable infrastructure. Following Azure best practices ensures security, reliability, and cost-effectiveness while leveraging cloud-native capabilities.

### V. Technology Stack Adherence

The application MUST strictly adhere to the defined technology stack to maintain consistency and leverage team expertise.

**Mandatory Stack**:
- **Frontend**: Vue 3 (Composition API preferred) with TypeScript and Tailwind CSS
- **Backend**: .NET Core 9 Minimal API
- **Database**: Azure CosmosDB (NoSQL)
- **Authentication**: JWT tokens
- **Hosting**: Microsoft Azure (Container Apps or App Service)

**Requirements**:
- New features MUST use the approved stack components
- Deviations from the stack MUST be justified with documented rationale and approved before implementation
- Frontend MUST use Vue 3 Composition API for new components
- Backend MUST use .NET Core 9 Minimal API patterns (no MVC controllers)
- Database access MUST use CosmosDB SDK with appropriate query patterns
- Dependencies MUST be kept up to date with security patches

**Rationale**: A consistent technology stack reduces complexity, improves team velocity, simplifies maintenance, and ensures all team members can contribute effectively across the codebase.

## Technology Constraints

### Frontend Standards

- Vue 3 components MUST use `<script setup>` syntax with Composition API
- State management MUST use Pinia (if needed) or Vue 3 reactivity primitives
- Styling MUST use Tailwind CSS utility classes for all UI components
- Custom CSS SHOULD be minimized; use Tailwind's `@apply` directive or component classes when needed
- Tailwind configuration MUST be customized for project branding (colors, fonts, spacing)
- TypeScript MUST be used for type safety in all .vue files and .ts modules
- Accessibility (a11y) standards MUST be followed (ARIA labels, semantic HTML, keyboard navigation)

### Backend Standards

- API endpoints MUST follow RESTful conventions (GET, POST, PUT, DELETE)
- Minimal API MUST use route groups for logical organization
- DTOs (Data Transfer Objects) MUST be used for request/response models
- Validation MUST be implemented using FluentValidation or Data Annotations
- Error handling MUST return consistent error response formats with appropriate HTTP status codes
- API versioning SHOULD be implemented for public endpoints
- Testing MUST use xUnit as the test framework with Shouldly for assertions

### Database Standards

- CosmosDB containers MUST have well-defined partition keys to optimize performance and cost
- Documents MUST have consistent schemas within a container
- Queries MUST avoid cross-partition operations where possible
- Change feed SHOULD be used for event-driven scenarios
- TTL (Time-To-Live) SHOULD be configured for temporary data

## Development Workflow

### Code Review Requirements

- All code MUST be reviewed by at least one other team member before merging
- Reviews MUST verify adherence to all constitutional principles
- Reviews MUST check for test coverage and passing tests
- Reviews MUST validate responsive design implementation
- Reviewers MUST verify Azure compatibility and security best practices

### Quality Gates

- All automated tests MUST pass
- Code coverage MUST meet or exceed 80% threshold
- Linter and formatter checks MUST pass (ESLint for frontend, .NET analyzers for backend)
- No high or critical security vulnerabilities in dependencies
- Build MUST succeed in Azure DevOps pipeline

### Branching Strategy

- Main branch (`main`) MUST always be in a deployable state
- Feature branches MUST be created from `main` using naming convention: `feature/###-description`
- Pull requests MUST be used for all changes to `main`
- Commits MUST be atomic and have clear, descriptive messages

## Governance

This constitution supersedes all other development practices and guidelines. All team members MUST be familiar with and adhere to these principles.

**Amendment Process**:
- Amendments MUST be proposed with clear justification
- Amendments MUST be reviewed and approved by the team lead
- Amendments MUST include a migration plan if existing code is affected
- Version number MUST be updated following semantic versioning:
  - MAJOR: Breaking changes to principles or removal of principles
  - MINOR: Addition of new principles or significant expansions
  - PATCH: Clarifications, wording improvements, minor refinements

**Compliance Verification**:
- All pull requests MUST verify constitutional compliance
- Code review checklist MUST include principle verification
- Complexity that violates principles MUST be explicitly justified and documented
- Regular audits SHOULD be conducted to ensure ongoing compliance

**Version**: 1.1.1 | **Ratified**: 2025-11-24 | **Last Amended**: 2025-11-24
