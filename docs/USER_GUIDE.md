# User Guide — Desktop Chatbot

Phase 05 implements the actual Windows Forms UI and composes the real Ollama service. The instructions below are the expected usage, pending manual Windows/live-model verification.

## 1. Prerequisites
- Windows, stable .NET 10 SDK and Windows desktop runtime (or Visual Studio .NET desktop development workload).
- Ollama for Windows installed and started; default endpoint http://localhost:11434.
- Downloaded `qwen2.5:1.5b` model. Cloud features disabled on the local server (see [LLM configuration](LLM_CONFIGURATION.md)).
- Sufficient storage and memory; first model download needs internet.

## 2. Setup
```powershell
git clone https://github.com/alaamadii/YMH219-Chatbot.git
cd YMH219-Chatbot
dotnet --info
dotnet restore Chatbot.slnx
dotnet build Chatbot.slnx --configuration Release
dotnet test Chatbot.slnx --configuration Release
ollama --version
ollama pull qwen2.5:1.5b
ollama list
dotnet run --project src/Chatbot.App --configuration Release
```
If already cloned, switch to main and pull the latest merged changes. Do not overwrite local edits. Phase branch can be checked out for review before merge.

## 3. Use the app
1. Confirm the displayed model matches the installed tag. The header does not claim active connectivity.
2. Type a question and click Send or press Enter. Use Shift+Enter to enter a newline.
3. During inference the pending user message and progress indicator appear; send and editing are disabled to prevent overlapping turns.
4. When a valid answer arrives, the user and assistant turn becomes committed in the transcript and the draft clears. Ask a follow-up; prior committed turns are sent in order.
5. Cancel stops the active request when the provider honors cancellation; the draft is preserved, previous successful turns remain.
6. If Ollama is unavailable, the status explains the problem. Start Ollama or install the indicated model and retry the preserved draft.
7. Clear conversation asks for confirmation, then removes the transcript and draft. If a request was waiting, the UI waits for it to settle before enabling a new send. Closing the window cancels active work.

## 4. Real demonstration checklist (record observed outcomes)
- Send "My study topic is encapsulation. Reply briefly." and observe actual answer.
- Ask "What topic did I mention?" to exercise prior context.
- Send Arabic or Turkish text and verify glyphs, readable wrapping, input and response.
- Stop Ollama and send another message. Confirm status, preserved draft and old transcript, then restart and retry.
- Send a question that takes time, cancel, confirm controls recover without fake answer; repeat with Clear.
- Resize the window and test keyboard navigation, selectable text and normal close while waiting.
- Capture at least two authentic screenshots: successful real conversation and either context follow-up or genuine error/recovery state. Do not manufacture replies/screenshots. Use synthetic study prompts only.

## 5. Limitations
Fixed model and local endpoint; no model selector, custom prompt UI, streaming, persistence or cloud integration. Clear and application restart remove history. LLM responses may be inaccurate, context windows have limits, and reply speed varies by machine. No manual GUI or live model evidence has been collected in the development workspace.
