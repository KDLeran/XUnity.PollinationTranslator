using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Net;
using XUnity.AutoTranslator.Plugin.Core.Endpoints;
using XUnity.AutoTranslator.Plugin.Core.Endpoints.Http;
using XUnity.AutoTranslator.Plugin.Core.Web;

internal class PollinationTranslatorEndpoint : HttpEndpoint
{
    private string? _model;
    private string? _userPrompt;
    private string? _baseUrl;

    public override string Id => "PollinationTranslate";
    public override string FriendlyName => "Pollination Translate";
    public override int MaxTranslationsPerRequest => 1;
    public override int MaxConcurrency => 1;

    public override void Initialize(IInitializationContext context)
    {
        context.DisableCertificateChecksFor("gen.pollinations.ai");
        
        _baseUrl = context.GetOrCreateSetting("Pollination", "BaseUrl", "https://gen.pollinations.ai/text");
        _model = context.GetOrCreateSetting("Pollination", "Model", "openai"); 
        _userPrompt = context.GetOrCreateSetting("Pollination", "Prompt", "Translate the following text to Russian.");
    }

    public override void OnCreateRequest(IHttpRequestCreationContext context)
    {
        var textToTranslate = context.UntranslatedTexts[0]; 
        
        var requestBody = new JObject();
        requestBody["model"] = _model;

        var messages = new JArray {
            new JObject { ["role"] = "system", ["content"] = _userPrompt },
            new JObject { ["role"] = "user", ["content"] = textToTranslate }
        };
        requestBody["messages"] = messages;

        var request = new XUnityWebRequest("POST", _baseUrl!, requestBody.ToString(Formatting.None));
        request.Headers[HttpRequestHeader.ContentType] = "application/json";

        context.Complete(request);
    }

    public override void OnExtractTranslation(IHttpTranslationExtractionContext context)
    {
        var data = context.Response.Data;
        if (string.IsNullOrEmpty(data)) {
            context.Fail("Empty response.");
            return;
        }

        try 
        {
            var jsonResponse = JObject.Parse(data);
            var translatedText = jsonResponse["choices"]?[0]?["message"]?["content"]?.ToString();

            if (!string.IsNullOrEmpty(translatedText))
            {
                context.Complete(translatedText!.Trim());
                return;
            }
            context.Fail("Failed to extract content.");
        }
        catch (Exception ex)
        {
            context.Fail("Error: " + ex.Message);
        }
    }
}
