document.querySelector("#code-03").textContent =
`
    public class WebFileServerClientController : Controller
    {
        private string? _url;
        private string? _projectName;
        private string? _group;
        private bool _cacheControl;

        public WebFileServerClientController()
        {
            _url = "http://localhost:5011";
            _projectName = "QA_WeDoFile";
            _group = "development";
            _cacheControl = true;
        }

        public async Task<IActionResult> Get(
            string id,
            int q = 0,
            float r = 125)
        {
            string fileName = id;

            string url =
                $"{_url}/Api/Get/{_projectName}/{_group}/{fileName}";

            // q ativa a compressão da imagem
            if (q > 0 && q < 100)
            {
                url += $"?q={q}&r={r}";
            }

            using var client = new HttpClient();

            var response = await client.GetAsync(url);

            response.EnsureSuccessStatusCode(); // colocar trycatch

            byte[] data = await response.Content.ReadAsByteArrayAsync();

            string? contentType = response.Content.Headers.ContentType?.MediaType;

            string? contentDisposition =
                response.Content.Headers.ContentDisposition?.FileNameStar ??
                response.Content.Headers.ContentDisposition?.FileName;

            Response.Headers["Content-Disposition"] =
                string.IsNullOrWhiteSpace(contentDisposition)
                    ? "inline"
                    : $"inline; filename=\"{contentDisposition}\"";

            if (_cacheControl)
            {
                Response.Headers.CacheControl = "public, max-age=31536000, immutable";
            }

            return File(
                data,
                contentType ?? "application/octet-stream");
        }
    }
`;