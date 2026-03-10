$baseUrl = "http://localhost:5071"

Write-Host "--- Admin Login ---"
$loginResponse = curl.exe -s -X POST -H "Content-Type: application/json" -d "{\`"Username\`":\`"admin\`", \`"Password\`":\`"admin\`"}" $baseUrl/api/auth/login
$loginJson = $loginResponse | ConvertFrom-Json
$token = $loginJson.token
Write-Host "Token length: $($token.Length)"

Write-Host "`n--- Admin Getting Products ---"
$productResponse = curl.exe -s -H "Authorization: Bearer $token" $baseUrl/api/product
Write-Host $productResponse

Write-Host "`n--- Admin Creating Product ---"
$createResponse = curl.exe -s -X POST -H "Authorization: Bearer $token" -H "Content-Type: application/json" -d "{\`"Id\`":4, \`"Name\`":\`"Tablet\`", \`"Price\`":299.99}" $baseUrl/api/product
Write-Host $createResponse

Write-Host "`n--- User Login ---"
$userLoginResponse = curl.exe -s -X POST -H "Content-Type: application/json" -d "{\`"Username\`":\`"user\`", \`"Password\`":\`"user\`"}" $baseUrl/api/auth/login
$userLoginJson = $userLoginResponse | ConvertFrom-Json
$userToken = $userLoginJson.token

Write-Host "`n--- User (Unauthorized) Creating Product ---"
$userCreateResponse = curl.exe -i -s -X POST -H "Authorization: Bearer $userToken" -H "Content-Type: application/json" -d "{\`"Id\`":5, \`"Name\`":\`"Phone\`", \`"Price\`":499.99}" $baseUrl/api/product
Write-Host $userCreateResponse | select -first 1
