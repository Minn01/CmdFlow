cmdflow
│
├── workflow
│ ├── create <name>
│ ├── list
│ ├── delete <name>
│ └── rename <old> <new>
│
├── step
│ ├── add <workflow> <command> [--name] [--delay] [--order]
│ ├── list <workflow>
│ ├── delete <stepId>
│ └── update <stepId> [--name] [--command] [--delay] [--order]
│
└── run <workflow>
