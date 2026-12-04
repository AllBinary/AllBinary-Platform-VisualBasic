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

    Public Class HtmlRow
        Inherits HtmlTag
        Public f_END As String
        Public f_START As String
        Public f_ENDTAG As String
        Public f_numberOfColumns As Integer
        Public f_before As String
        Public f_after As String
        Public f_htmlCellsVector As BasicArrayList

        Private Sub jfields_HtmlRow()
            Me.f_END = ">"
            Me.f_START = "<tr "
            Me.f_ENDTAG = "</tr>"
            Me.f_numberOfColumns = 0
        End Sub
    

        Public Sub New(ByVal before As String, ByVal after As String)
            Me.jfields_HtmlRow()
        Me.f_before = JString.newString(before)
        Me.f_after = JString.newString(after)
        Me.f_htmlCellsVector = New BasicArrayListD()
        End Sub
    

        Public Overridable Overloads Sub addCell(ByVal htmlCell_ As HtmlCell)
        Me.f_htmlCellsVector.add(htmlCell_)
        Me.f_numberOfColumns += 1
        End Sub
    

        Public Overridable Overloads Function getNumberOfColumns() As Integer
        Return Me.f_numberOfColumns
        End Function
    

        Public Overrides Function ToString() As String
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
        Dim result As String = stringUtil_.f_EMPTY_STRING
        Dim attributeKeys As Object() = Me.f_otherAttributes.keySet().toArray()
        Dim attributeSize As Integer = attributeKeys.Length
        Dim cellSize As Integer = Me.f_htmlCellsVector.size()
        result = Me.f_before
        result = JR.str(result) & JR.str(Me.f_START)
        result = JR.str(result) & " "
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
        If True Then
        Dim i As Integer = 0
        Do While i < cellSize
            result = JR.str(result) & JR.str(JR.toString(Me.f_htmlCellsVector.[get](i)))
            result = JR.str(result) & " "
        jcontinue2:
            i += 1
        Loop
        End If
        jbreak2:
        result = JR.str(result) & JR.str(Me.f_ENDTAG)
        result = JR.str(result) & JR.str(Me.f_after)
        Return result
        End Function
    End Class

End Namespace

