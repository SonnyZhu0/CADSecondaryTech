Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Text
Imports System.Text.Json
Imports System.Threading.Tasks

Module CadApiCaller

    Private ReadOnly ApiBaseUrl As String = "http://localhost:5000"
    Private ReadOnly ApiKey As String = "replace-with-secure-key"

    Async Function Main() As Task
        Dim request = New With {
            .sourceSystem = "MES",
            .correlationId = Guid.NewGuid().ToString("N"),
            .productCode = "CELL-21700",
            .productRevision = "B",
            .requestedBy = "mes-service",
            .templateCode = "BATTERY_CELL_TEMPLATE",
            .outputPartName = "CELL_21700_B",
            .parameters = New Dictionary(Of String, String) From {
                {"diameter", "21.2"},
                {"height", "70.1"},
                {"capacity", "5000"}
            },
            .generateAssembly = False,
            .publishToPdm = True
        }

        Dim payload = JsonSerializer.Serialize(request)

        Using http As New HttpClient()
            http.DefaultRequestHeaders.Accept.Add(New MediaTypeWithQualityHeaderValue("application/json"))
            http.DefaultRequestHeaders.Add("X-API-KEY", ApiKey)

            Dim content = New StringContent(payload, Encoding.UTF8, "application/json")
            Dim response = Await http.PostAsync(ApiBaseUrl & "/api/workflows/parametric-modeling", content)
            Dim body = Await response.Content.ReadAsStringAsync()

            Console.WriteLine("Status: " & CInt(response.StatusCode))
            Console.WriteLine(body)
        End Using
    End Function

End Module
