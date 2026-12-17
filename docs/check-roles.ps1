# PowerShell 7. Запускайте только на своей локальной учебной базе.
$ErrorActionPreference = 'Stop'
function Invoke-LabRequest($Method,$Route,$Expected,$Body,$Token) {
    $headers = @{}
    if ($Token) { $headers.Authorization = "Bearer $Token" }
    $params = @{Uri="http://localhost:5000/api/$Route";Method=$Method;Headers=$headers;SkipHttpErrorCheck=$true}
    if ($Body) {
        $params.Body = ($Body | ConvertTo-Json -Compress)
        $params.ContentType = 'application/json; charset=utf-8'
    }
    $reply = Invoke-WebRequest @params
    if ($reply.StatusCode -ne $Expected) { throw "$Method $Route $($reply.StatusCode)" }
    Write-Host "$Method $Route $Expected"
    if ($reply.Content) { return ($reply.Content | ConvertFrom-Json) }
}
$tokens = @{}
foreach ($name in 'desk','field','second','lead') {
    $pwdValue = Read-Host "Пароль $name" -MaskInput
    $tokens[$name] = (Invoke-LabRequest POST auth/login 200 @{login=$name;password=$pwdValue}).accessToken
}
$data = @{title='Сверка показаний УУ-17';siteId=1;description='Сверка с ведомостью предыдущего месяца.'}
$null = Invoke-LabRequest POST tickets 401 $data
$null = Invoke-LabRequest POST tickets 403 $data $tokens.lead
$ticket = Invoke-LabRequest POST tickets 201 $data $tokens.desk
$route = "tickets/$($ticket.id)"
$change = @{status='InProgress'}
$null = Invoke-LabRequest PATCH "$route/status" 409 $change $tokens.field
$null = Invoke-LabRequest PATCH "$route/assignee" 200 @{assigneeUserId=2} $tokens.desk
$null = Invoke-LabRequest PATCH "$route/status" 403 $change $tokens.second
$null = Invoke-LabRequest PATCH "$route/status" 200 $change $tokens.field
Invoke-LabRequest GET $route 200 $null $tokens.field
