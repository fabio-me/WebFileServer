document.querySelector("#code-01").textContent =
`
using Newtonsoft.Json;
using System.Net.Http.Headers;

private class WeDoFileUploadSaveServerResponse
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public string? FileName { get; set; }
};

[HttpPost]
private async Task<WeDoFileUploadSaveServerResponse> SaveFromWeDoFileUploadSaveServer(IFormFile file)
{
    try
    {
        const string URL_SERVER = "http://localhost:5011";
        const string API_KEY_SERVER = "key_7194f9c8-61c2-4ba6-8c47-aec4cd70ed53";
        const string PROJECT_NAME = "QA_WeDoFile";
        const string GROUP = "development";

        using var client = new HttpClient();
        using var content = new MultipartFormDataContent();
        using var fileStream = file.OpenReadStream();
        var fileContent = new StreamContent(fileStream);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

        content.Add(fileContent, "file", file.FileName);

        var response = await client.PostAsync(
            $"{URL_SERVER}/File/Upload?project_name={PROJECT_NAME}&group={GROUP}&api_key_server={API_KEY_SERVER}",
            content
        );

        response.EnsureSuccessStatusCode();
        var responseBody = await response.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<WeDoFileUploadSaveServerResponse>(responseBody)
            ?? new WeDoFileUploadSaveServerResponse();
    }
    catch (Exception ex)
    {
        var exception = new WeDoFileUploadSaveServerResponse();
        exception.Message = ex.Message;
        return exception;
    }
}

WeDoFileUploadSaveServerResponse weDoFileUploadSaveServerResponse = await SaveFromWeDoFileUploadSaveServer(enderecoViewModel.comprovanteDeEndereco);
`;