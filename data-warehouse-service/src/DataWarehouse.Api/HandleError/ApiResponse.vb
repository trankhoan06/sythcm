Imports System.Collections.Generic
Imports System.Linq
Imports System.Text.Json.Serialization

Namespace HandleError

    ''' <summary>
    ''' Response body of every route (spec section 5): success, partial success
    ''' and errors share one shape.
    ''' <code>{"code":200,"message":"Thành công","total":1,"totalError":0,"data":[]}</code>
    ''' </summary>
    Public NotInheritable Class ApiResponse

        ''' <summary>Result code, normally equal to the HTTP status.</summary>
        <JsonPropertyName("code")>
        Public Property Code As Integer

        <JsonPropertyName("message")>
        Public Property Message As String = ""

        ''' <summary>Records accepted and written to the warehouse.</summary>
        <JsonPropertyName("total")>
        Public Property Total As Integer

        ''' <summary>Records rejected: one per entry in Data.</summary>
        <JsonPropertyName("totalError")>
        Public ReadOnly Property TotalError As Integer
            Get
                Return Data.Count
            End Get
        End Property

        ''' <summary>One entry per rejected record; empty on full success.</summary>
        <JsonPropertyName("data")>
        Public Property Data As IReadOnlyList(Of RecordError) = Array.Empty(Of RecordError)()

        Public Shared Function Success(total As Integer) As ApiResponse
            Return New ApiResponse With {.Code = 200, .Message = Messages.Success, .Total = total}
        End Function

    End Class

    ''' <summary>
    ''' A rejected record (spec 5.3). Stt is the record position in the request
    ''' "data" array, starting at 1.
    ''' </summary>
    Public NotInheritable Class RecordError

        <JsonPropertyName("stt")>
        Public Property Stt As Integer

        ''' <summary>Key fields of the record (e.g. MA_LK, MA_GCS) to locate it.</summary>
        <JsonPropertyName("key")>
        Public Property Key As IDictionary(Of String, Object) = New Dictionary(Of String, Object)()

        ''' <summary>Messages of all field errors, joined with "; ".</summary>
        <JsonPropertyName("message")>
        Public ReadOnly Property Message As String
            Get
                Return String.Join("; ", Errors.Select(Function(e) e.Message))
            End Get
        End Property

        <JsonPropertyName("errorCount")>
        Public ReadOnly Property ErrorCount As Integer
            Get
                Return Errors.Count
            End Get
        End Property

        <JsonPropertyName("errors")>
        Public Property Errors As IList(Of FieldError) = New List(Of FieldError)()

    End Class

    ''' <summary>One failed check on one field (spec 5.3).</summary>
    Public NotInheritable Class FieldError

        ''' <summary>Field code, e.g. GIOI_TINH.</summary>
        <JsonPropertyName("field")>
        Public Property Field As String = ""

        ''' <summary>Field label, e.g. "Giới tính".</summary>
        <JsonPropertyName("fieldName")>
        Public Property FieldName As String = ""

        ''' <summary>Rule that failed, see <see cref="ValidationRules"/>.</summary>
        <JsonPropertyName("rule")>
        Public Property Rule As String = ""

        <JsonPropertyName("value")>
        Public Property Value As Object

        <JsonPropertyName("message")>
        Public Property Message As String = ""

    End Class

    ''' <summary>Stable values of FieldError.Rule.</summary>
    Public Module ValidationRules
        Public Const Required As String = "REQUIRED"
        Public Const DataType As String = "DATA_TYPE"
        Public Const MaxLength As String = "MAX_LENGTH"
        Public Const Format As String = "FORMAT"
        Public Const Catalog As String = "CATALOG"
        Public Const Duplicate As String = "DUPLICATE"
        Public Const Logic As String = "LOGIC"
    End Module

End Namespace
