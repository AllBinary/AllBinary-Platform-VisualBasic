' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
' 
' By agreeing to this license you and any business entity you represent are
' legally bound to the AllBinary Open License Version 1 legal agreement.
' 
' You may obtain the AllBinary Open License Version 1 legal agreement from
' AllBinary or the root directory of AllBinary's AllBinary Platform repository.
' 
' Created By: Travis Berthelot
'  
Namespace AllBinary

    Public Class HtmlForm
        Public f_FORMBEGIN As String
        Public f_END As String
        Public f_FORMEND As String
        Public f_ACTION_u6 As String
        Public f_GET As String
        Public f_POST As String
        Public f_METHODS As String()
        Public f_METHOD_u6 As String
        Public f_method_u0 As String
        Public f_action_u0 As String
        Public f_inputs As BasicArrayList

        Private Sub jfields_HtmlForm()
            Me.f_FORMBEGIN = "<form "
            Me.f_END = ">"
            Me.f_FORMEND = "</form>"
            Me.f_ACTION_u6 = ("ACTION=" & """" & "")
            Me.f_GET = ("GET" & """" & "")
            Me.f_POST = ("POST" & """" & "")
            Me.f_METHODS = New String() {Me.f_GET, Me.f_POST}
            Me.f_METHOD_u6 = ("METHOD=" & """" & "")
        End Sub
    

        Public Sub New(ByVal action As String)
            Me.jfields_HtmlForm()
        Me.f_action_u0 = action
        Me.f_inputs = New BasicArrayListD()
        End Sub
    

        Public Overridable Overloads Sub setPost()
        Me.f_method_u0 = Me.f_POST
        End Sub
    

        Public Overridable Overloads Sub setGet()
        Me.f_method_u0 = Me.f_GET
        End Sub
    

        Public Overridable Overloads Sub addInput(ByVal htmlInput_ As HtmlInput)
        Me.f_inputs.add(htmlInput_)
        End Sub
    

        Public Overridable Overloads Sub addTable(ByVal htmlTable_ As HtmlTable)
        Me.f_inputs.add(htmlTable_)
        End Sub
    

        Public Overrides Function ToString() As String
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
        Dim result As String = stringUtil_.f_EMPTY_STRING
        Dim inputArray As Object() = Me.f_inputs.toArray()
        Dim inputSize As Integer = inputArray.Length
        result = Me.f_FORMBEGIN
        result = JR.str(result) & JR.str(Me.f_METHOD_u6)
        result = JR.str(result) & JR.str(Me.f_method_u0)
        result = JR.str(result) & JR.str(("" & """" & " "))
        result = JR.str(result) & JR.str(Me.f_ACTION_u6)
        result = JR.str(result) & JR.str(Me.f_action_u0)
        result = JR.str(result) & JR.str(("" & """" & " "))
        result = JR.str(result) & JR.str(Me.f_END)
        If True Then
        Dim i As Integer = 0
        Do While i < inputSize
            result = JR.str(result) & JR.str(JR.toString(inputArray(i)))
            result = JR.str(result) & " "
        jcontinue1:
            i += 1
        Loop
        End If
        jbreak1:
        result = JR.str(result) & JR.str(Me.f_FORMEND)
        Return result
        End Function
    End Class

End Namespace

