# \# AYMAN — AI Assistant Platform

# 

# AYMAN is a modular AI-assistant project built with \*\*C# and .NET 11\*\*. Its current codebase focuses on a provider-based AI brain, conversation handling, and persistent memory using \*\*Entity Framework Core and SQL Server\*\*.

# 

# > \*\*Project status:\*\* This repository contains the foundational Brain, provider, storage, and test projects. Features such as Somali speech, desktop vision, Windows computer control, cinematic video generation, and production DevOps are product goals for future implementation; they should not be considered complete merely because they appear in this roadmap.

# 

# \## Vision and product goals

# 

# The long-term goal is to develop AYMAN into a general-purpose assistant that can:

# 

# \- Communicate naturally in \*\*Af-Soomaali\*\*, through text and (when speech services are integrated) voice.

# \- Support multilingual conversations and programming-related assistance.

# \- Route requests to different AI model providers through a common abstraction.

# \- Retain conversation history and useful memory with user-appropriate controls.

# \- Add visual understanding and, with explicit user authorization, Windows desktop interaction.

# \- Grow toward media-generation workflows, online research, and software-development assistance.

# 

# \## Current solution structure

# 

# ```text

# AYMAN-master/

# ├── AYMAN.slnx

# ├── AYMAN.Brain.Core/

# ├── AYMAN.Brain.Providers/

# ├── AYMAN.Brain.Storage/

# └── AYMAN.Brain.Test/

# ```

# 

# \### Projects

# 

# | Project | Responsibility |

# |---|---|

# | AYMAN.Brain.Core | Shared AI contracts, conversation abstractions, provider selection, and brain orchestration. |

# | AYMAN.Brain.Providers | Provider integrations for Cloudflare, Gemini, Groq, NVIDIA, and OpenRouter. |

# | AYMAN.Brain.Storage | EF Core persistence, SQL Server, memory, and conversation services. |

# | AYMAN.Brain.Test | Executable project for testing current components. |

# 

# \## AI brain and provider integrations

# 

# Provider implementations currently present include:

# 

# \- Cloudflare

# \- Google Gemini

# \- Groq

# \- NVIDIA

# \- OpenRouter

# 

# Verify credentials, model identifiers, endpoints, quotas, and live API calls before relying on each integration.

# 

# \## Conversations and memory

# 

# The current code includes conversation and message models, memory services, and an EF Core SQL Server storage layer.

# 

# Memory should provide clear user controls, protect private information, and support inspection and deletion.

# 

# \## Technology stack

# 

# \- C#

# \- .NET 11

# \- Entity Framework Core 11

# \- Microsoft SQL Server

# \- Google.GenAI

# \- Microsoft.Extensions.Http

# \- Visual Studio

# 

# \## Prerequisites

# 

# Install the .NET 11 SDK and configure a SQL Server instance. Obtain API credentials for the providers you intend to test.

# 

# \## Getting started

# 

# 1\. Clone or extract this repository.

# 2\. Open AYMAN.slnx in Visual Studio.

# 3\. Configure your SQL Server connection securely.

# 4\. Configure provider API credentials.

# 5\. Restore packages:

# 

# ```bash

# dotnet restore AYMAN.slnx

# ```

# 

# 6\. Build:

# 

# ```bash

# dotnet build AYMAN.slnx

# ```

# 

# 7\. Run the test project:

# 

# ```bash

# dotnet run --project AYMAN.Brain.Test/AYMAN.Brain.Test.csproj

# ```

# 

# \## Configuration and secret management

# 

# \- Use .NET User Secrets for local API keys.

# \- Never commit API keys or passwords.

# \- Keep production connection strings outside source control.

# \- Use separate development and production credentials.

# 

# \## Development roadmap

# 

# \### 1. Somali-first communication

# \- Af-Soomaali as the default language.

# \- Somali speech-to-text and text-to-speech.

# \- Multilingual conversations.

# 

# \### 2. Vision and Windows Computer Use

# \- Screen and image understanding.

# \- Permission-based Windows desktop automation.

# \- Confirmation for sensitive actions.

# \- Action history and emergency stop.

# 

# \### 3. Media and research

# \- Image and cinematic video generation integrations.

# \- Online research with source links.

# 

# \### 4. DevOps and infrastructure

# \- Docker containers.

# \- Kubernetes deployment.

# \- Windows Server support.

# \- CI/CD pipelines.

# \- Monitoring, backup, and recovery.

# 

# \## Security principles

# 

# 1\. Never hard-code secrets.

# 2\. Apply least-privilege access.

# 3\. Request permission for camera, microphone, screen, and desktop access.

# 4\. Validate all tool actions.

# 5\. Maintain security logs without exposing secrets.

# 6\. Test provider failures and rate limits.

# 

# \## Contributing

# 

# Keep provider-specific code inside AYMAN.Brain.Providers, shared orchestration inside AYMAN.Brain.Core, and persistence inside AYMAN.Brain.Storage.

# 

# Add tests when changing behavior.

# 

# \## License

# 

# No license information was identified in the supplied repository snapshot. Add a LICENSE file before distributing the project.

