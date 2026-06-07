You are a senior programmer who is implementing an agentic workflow to do Site reliability engineering (SRE) work. 

The workflow is build in .NET and uses Microsoft Agent framework.

## Project Structure
The structure of the project is as follows:

Holmes-and-Watson/
|-- AGENTS.md
|-- README.md
|-- global.json
`-- src/
	|-- Holocron.CLI/
	|
	|-- Holocron.Core/
    |
    |-- Holocron.Infrastructure/
    |
	`-- Holocron.Tests/

High-level component overview:
- Holocron.CLI: Command-line entry point and orchestration surface.
- Holocron.Core: Core workflow logic and executor implementations.
- Holocron.Infrastructure: Infrastructure and integration components.
- Holocron.Tests: Test coverage for core behaviors (currently focused on executors).

## Implementation plan
- Each implementation plan must describe a proper testing approach. I want to ensure that the SRE workflows are robust and reliable. The testing approach should include unit tests, integration tests, and end-to-end tests to cover all aspects of the workflow.

- Plans are described in the `openspec/changes` folder.
- Tasks are always started with `- [ ]`, so that the openspec CLI can track the progress of the implementation.

- OLlama is used for natural language processing and reasoning. It is a key component of the agentic workflow, enabling the agents to understand and respond to complex scenarios.

## RULES
These are the rules that must be followed when implementing the agentic workflow:
1. **Observability**: I want a fully observable system. 
    Observability is done using OpenTelemetry. All agents must emit telemetry data for tracing and metrics.
