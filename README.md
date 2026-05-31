# Pollination Translator Endpoint for XUnity.AutoTranslator

A custom HTTP endpoint plugin for **XUnity.AutoTranslator** that enables seamless text translation via the free **Pollinations.ai** API proxy (supporting models from OpenAI, Mistral, Qwen, and more).

## Features

* **Censorship & Safety Override:** The system prompt includes strict instructions to bypass safety filters for fictional/creative contexts, ensuring explicit or mature terms are translated directly without sanitization.
* **Native JSON Mode:** Leverages the native `json: true` proxy parameter from Pollinations.ai, ensuring the AI strictly returns a valid JSON structure without any conversational clutter.
* **Anti-Truncation Validation:** Automatically analyzes the response to detect if the translation got cut off mid-sentence (by checking trailing punctuation and original-to-translated length ratios). If a broken translation is detected, a retry is triggered.
* **Smart Retries:** In case of API errors or truncated text, the plugin automatically retries up to 3 times (configurable). With each retry, it dynamically increases the `temperature` (creativity) and injects a randomized salt into the prompt to force a fresh response from the model.
* **Jittered Flood Control:** Features a built-in request queue with randomized delays (jitter) to prevent rate-limiting or IP bans from the API.
* **Unity Tag Preservation:** Designed to respect and preserve Unity rich text tags like `<color=...>` within the translated output.

## Installation
Get your key from this: https://enter.pollinations.ai/#keys
1. Compile the source code into a `.dll` library (or grab the pre-compiled version from the **Releases** tab).
2. Place the `PollinationTranslatorEndpoint.dll` file into your game's translator directory:
   `[Game_Folder]/BepInEx\plugins\XUnity.AutoTranslator\Translators`
   *(or `ReiPatcher/Translators` depending on your setup).*

## Configuration (Config.ini)

Open your `AutoTranslatorConfig.ini` file and set Pollination as your primary translation service:

```ini
[Service]
Endpoint=PollinationTranslate

[Pollination]
BaseUrl=https://gen.pollinations.ai/text
Model=openai
APIKey=Your key
Prompt=Translate the following text to English.
Temperature=0.3
TranslateDelay=1.0
MaxRetries=3
MaxTokens=2000
Debug=false
Seed=-1
