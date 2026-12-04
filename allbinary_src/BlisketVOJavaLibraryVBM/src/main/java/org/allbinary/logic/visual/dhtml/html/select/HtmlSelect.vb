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

    Public Class HtmlSelect
        Inherits HtmlTag
        Public f_END As String
        Public f_STARTSELECT As String
        Public f_ENDSELECT As String
        Public f_SIZE_u4 As String
        Public f_NAME_u4 As String
        Public f_STARTOPTION As String
        Public f_SELETED As String
        Public f_ENDOPTION As String
        Public f_before As String
        Public f_name_u0 As String
        Public f_after As String
        Public f_size_u0 As String
        Public f_selected As String
        Public f_options As BasicArrayList
        Public f_multiple As String
        Public f_isMultipleSelect As Boolean

        Private Sub jfields_HtmlSelect()
            Me.f_END = ">"
            Me.f_STARTSELECT = "<SELECT "
            Me.f_ENDSELECT = "</SELECT>"
            Me.f_SIZE_u4 = ("SIZE=" & """" & "")
            Me.f_NAME_u4 = ("NAME=" & """" & "")
            Me.f_STARTOPTION = "<OPTION"
            Me.f_SELETED = "SELECTED"
            Me.f_ENDOPTION = "</OPTION>"
            Me.f_multiple = "multiple"
            Me.f_isMultipleSelect = False
        End Sub
    

        Public Sub New(ByVal before As String, ByVal size_ As String, ByVal name As String, ByVal after As String)
            Me.jfields_HtmlSelect()
        Me.f_before = before
        Me.f_size_u0 = size_
        Me.f_name_u0 = name
        Me.f_after = after
        Me.f_options = New BasicArrayListD()
        End Sub
    

        Public Overridable Overloads Sub addOption(ByVal key As String)
        Me.f_options.add(key)
        End Sub
    

        Public Overridable Overloads Sub addOptions(ByVal fileName As String)
        Try
            Dim lineReader_ As LineReader = New LineReader(fileName)
            Do While lineReader_.hasNext()
                Dim [option] As String = lineReader_.[next]()
                Me.addOption([option])
            jcontinue1:
            Loop
            jbreak1:
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.addOption("Error")
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub setSelected(ByVal selected As String)
        Me.f_selected = selected
        End Sub
    

        Public Overridable Overloads Function isMultiple() As Boolean
        Return Me.f_isMultipleSelect
        End Function
    

        Public Overridable Overloads Sub setMultiple(ByVal value As Boolean)
        Me.f_isMultipleSelect = value
        End Sub
    

        Public Overloads Function getOptions() As String
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
        Dim result As String = stringUtil_.f_EMPTY_STRING
        Dim optionsArray As Object() = Me.f_options.toArray()
        Dim optionsSize As Integer = optionsArray.Length
        If True Then
        Dim i As Integer = 0
        Do While i < optionsSize
            Dim value As String = CType(optionsArray(i), String)
            If (value IsNot Nothing) AndAlso (JString.compareTo(value, stringUtil_.f_EMPTY_STRING) <> 0) Then
                result = JR.str(result) & JR.str(Me.f_STARTOPTION)
                result = JR.str(result) & JR.str(Me.f_END)
                result = JR.str(result) & JR.str(value)
                result = JR.str(result) & JR.str(Me.f_ENDOPTION)
            End If
        jcontinue2:
            i += 1
        Loop
        End If
        jbreak2:
        Return result
        End Function
    

        Public Overrides Function ToString() As String
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
        Dim result As String = stringUtil_.f_EMPTY_STRING
        Dim attributeKeys As Object() = Me.f_otherAttributes.keySet().toArray()
        Dim attributeSize As Integer = attributeKeys.Length
        result = Me.f_before
        result = JR.str(result) & JR.str(Me.f_STARTSELECT)
        result = JR.str(result) & JR.str(Me.f_NAME_u4)
        result = JR.str(result) & JR.str(Me.f_name_u0)
        result = JR.str(result) & JR.str(("" & """" & " "))
        result = JR.str(result) & JR.str(Me.f_SIZE_u4)
        result = JR.str(result) & JR.str(Me.f_size_u0)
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
        jcontinue3:
            i += 1
        Loop
        End If
        jbreak3:
        If Me.isMultiple() Then
        result = JR.str(result) & " " & JR.str(Me.f_multiple) & " "
        End If
        result = JR.str(result) & JR.str(Me.f_END)
        result = JR.str(result) & JR.str(Me.getOptions())
        result = JR.str(result) & JR.str(Me.f_ENDSELECT)
        result = JR.str(result) & JR.str(Me.f_after)
        Return result
        End Function
    End Class

End Namespace

