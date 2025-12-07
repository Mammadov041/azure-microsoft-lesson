using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

using MyBlobTrigger = Microsoft.Azure.Functions.Worker.BlobTriggerAttribute;
using MyBlob = Microsoft.Azure.WebJobs.BlobAttribute;

namespace BlobTriggerTest
{
    public class Function1
    {
        private readonly ILogger<Function1> _logger;

        public Function1(ILogger<Function1> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Input Binding
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        [Function(nameof(Function1))]
        public async Task Run([BlobTrigger("products/{name}", Connection = "AzureWebJobsStorage")] Stream inputBlob, string name)
        {
            using var blobStreamReader = new StreamReader(inputBlob);
            var content = await blobStreamReader.ReadToEndAsync();
            _logger.LogInformation($"C# Blob trigger function Processed blob\n Name: {name} \n Data: {content}");
        }

        /// <summary>
        /// OutPut Binding
        /// </summary>
        /// <param name="inputBlob"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        [Function("OutputFunction")]
        [BlobOutput("productscopy/{name}",Connection ="AzureWebJobsStorage")]
        public async Task<byte[]> Run2([BlobTrigger("products/{name}",Connection ="AzureWebJobsStorage")] byte[] inputBlob,string name)
        {
            _logger.LogInformation($"Blob {name} copied to output source succesfully .");
            return inputBlob;
        }
    }
}
