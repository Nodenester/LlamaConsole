# LlamaConsole

**Built November 2023** -- one of the earliest local LLM inference experiments, before most people even knew you could run language models on your own hardware.

> This is an archived project preserved as-is. It is not actively maintained.

## What it does

A C# console application that loads a quantized LLaMA 2 model (GGUF format) and runs interactive chat inference locally. Features include:

- **Local LLaMA inference** via LLamaSharp with CUDA 12 GPU acceleration
- **Interactive chat loop** with configurable temperature and anti-prompt stopping
- **Wikipedia search integration** for augmented responses (early RAG experiment)
- **Session save/restore** for persistent conversations

## Tech Stack

| Component | Version |
|-----------|---------|
| .NET | 6.0 |
| LLamaSharp | 0.6.0 |
| LLamaSharp.Backend.Cuda12 | 0.6.0 |
| Newtonsoft.Json | 13.0.3 |
| Model | LLaMA 2 7B Guanaco QLoRA (Q6_K GGUF) |
| IDE | Visual Studio 2022 (v17.7) |

## Usage

1. Place a GGUF model file in the project directory (or update the path in `Program.cs`)
2. Build and run:
   ```
   dotnet build
   dotnet run --project LlamaConsole
   ```
3. Chat with the model in your terminal. Type `stop` to exit.

## Timeline

- **November 8, 2023** -- Initial creation. Solution, Wikipedia search function, project file.
- **January 10, 2024** -- Minor tweaks to Program.cs.

## License

MIT

---

*Archived project. No further development planned.*
