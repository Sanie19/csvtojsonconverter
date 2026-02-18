$uri = "http://localhost:5020/api/JsonValidation/validate_json"
$filePath = "C:\Users\sanie\source\repos\CsvToJsonConverter\data\customers-100000.json"


if (!(Test-Path $filePath)) {
    Write-Host "File not found"
    return
}

Add-Type -AssemblyName System.Net.Http

$client = New-Object System.Net.Http.HttpClient
$content = New-Object System.Net.Http.MultipartFormDataContent

$fileStream = [System.IO.File]::OpenRead($filePath)
$fileContent = New-Object System.Net.Http.StreamContent($fileStream)
$fileContent.Headers.ContentType = "application/json"

$content.Add($fileContent, "file", "text.json")

$response = $client.PostAsync($uri, $content).Result
$result = $response.Content.ReadAsStringAsync().Result

Write-Host "Server response:" $result


