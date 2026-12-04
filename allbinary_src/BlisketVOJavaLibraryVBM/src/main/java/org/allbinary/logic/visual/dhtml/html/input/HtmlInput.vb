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

    Public Class HtmlInput
        Inherits HtmlTag
        Public f_END As String
        Public f_STARTINPUT As String
        Public f_ENDINPUT As String
        Public f_TYPE_u4 As String
        Public f_NAME_u4 As String
        Public f_before As String
        Public f_type_u0 As String
        Public f_name_u0 As String
        Public f_after As String

        Private Sub jfields_HtmlInput()
            Me.f_END = ">"
            Me.f_STARTINPUT = "<INPUT "
            Me.f_ENDINPUT = "</INPUT>"
            Me.f_TYPE_u4 = ("TYPE=" & """" & "")
            Me.f_NAME_u4 = ("NAME=" & """" & "")
        End Sub
    

        Public Sub New(ByVal before As String, ByVal type As String, ByVal name As String, ByVal after As String)
            Me.jfields_HtmlInput()
        Me.f_before = before
        Me.f_type_u0 = type
        Me.f_name_u0 = name
        Me.f_after = after
        End Sub
    

        Public Overrides Function ToString() As String
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
        Dim result As String = stringUtil_.f_EMPTY_STRING
        Dim attributeKeys As Object() = Me.f_otherAttributes.keySet().toArray()
        Dim attributeSize As Integer = attributeKeys.Length
        result = Me.f_before
        result = JR.str(result) & JR.str(Me.f_STARTINPUT)
        result = JR.str(result) & JR.str(Me.f_TYPE_u4)
        result = JR.str(result) & JR.str(Me.f_type_u0)
        result = JR.str(result) & JR.str(("" & """" & " "))
        result = JR.str(result) & JR.str(Me.f_NAME_u4)
        result = JR.str(result) & JR.str(Me.f_name_u0)
        result = JR.str(result) & JR.str(("" & """" & " "))
        If True Then
        Dim i As Integer = 0
        Do While i < attributeSize
            Dim key As String = CType(attributeKeys(i), String)
            Dim value As String = CType(Me.f_otherAttributes.[get](key), String)
            If (value IsNot Nothing) AndAlso (JString.compareTo(value, stringUtil_.f_EMPTY_STRING) <> 0) Then
                result = JR.str(result) & JR.str(key)
                result = JR.str(result) & JR.str(("=" & """" & ""))
                result = JR.str(result) & JR.str(value)
                result = JR.str(result) & JR.str(("" & """" & " "))
            End If
        jcontinue1:
            i += 1
        Loop
        End If
        jbreak1:
        result = JR.str(result) & JR.str(Me.f_END)
        result = JR.str(result) & JR.str(Me.f_ENDINPUT)
        result = JR.str(result) & JR.str(Me.f_after)
        Return result
        End Function
    End Class

End Namespace

