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

    Public Class HtmlTable
        Inherits HtmlTag
        Public f_END As String
        Public f_START As String
        Public f_ENDTAG As String
        Public f_CLASS As String
        Public f_DIRECTION As String
        Public f_ID As String
        Public f_LANG As String
        Public f_UNITS As String
        Public f_BORDER_u6 As String
        Public f_CELLPADDING_u11 As String
        Public f_CELLSPACING_u11 As String
        Public f_COLS As String
        Public f_FLOAT As String
        Public f_FRAME As String
        Public f_RULES As String
        Public f_STYLE_u5 As String
        Public f_BORDERCOLLAPSE As String
        Public f_numberOfColumns As Integer
        Public f_before As String
        Public f_border_u0 As String
        Public f_cellpadding_u0 As String
        Public f_cellspacing_u0 As String
        Public f_style_u0 As String
        Public f_name As String
        Public f_after As String
        Public f_htmlRowsVector As BasicArrayList

        Private Sub jfields_HtmlTable()
            Me.f_END = ">"
            Me.f_START = "<table "
            Me.f_ENDTAG = "</table>"
            Me.f_CLASS = "class"
            Me.f_DIRECTION = "dir"
            Me.f_ID = "id"
            Me.f_LANG = "lang"
            Me.f_UNITS = "units"
            Me.f_BORDER_u6 = "border"
            Me.f_CELLPADDING_u11 = "cellpadding"
            Me.f_CELLSPACING_u11 = "cellspacing"
            Me.f_COLS = "cols"
            Me.f_FLOAT = "float"
            Me.f_FRAME = "frame"
            Me.f_RULES = "rules"
            Me.f_STYLE_u5 = "style"
            Me.f_BORDERCOLLAPSE = "border-collapse: collapse"
            Me.f_numberOfColumns = 0
        End Sub
    

        Public Sub New(ByVal before As String, ByVal cellpadding As String, ByVal cellspacing As String, ByVal after As String)
            Me.jfields_HtmlTable()
        Me.f_before = before
        Me.f_cellpadding_u0 = cellpadding
        Me.f_cellspacing_u0 = cellspacing
        Me.f_after = after
        Me.f_htmlRowsVector = New BasicArrayListD()
        Me.addAttribute(Me.f_BORDER_u6, CommonPhoneStrings.getInstance().f_ZERO)
        Me.addAttribute(Me.f_CELLPADDING_u11, Me.f_cellpadding_u0)
        Me.addAttribute(Me.f_CELLSPACING_u11, Me.f_cellspacing_u0)
        Me.addAttribute(Me.f_STYLE_u5, Me.f_BORDERCOLLAPSE)
        End Sub
    

        Public Overridable Overloads Sub addRow(ByVal htmlRow_ As HtmlRow)
        If Me.f_numberOfColumns < htmlRow_.getNumberOfColumns() Then
        Me.f_numberOfColumns = htmlRow_.getNumberOfColumns()
        End If
        Me.f_htmlRowsVector.add(htmlRow_)
        End Sub
    

        Public Overrides Function ToString() As String
        Dim stringUtil_ As StringUtil = StringUtil.getInstance()
        Dim result As String = stringUtil_.f_EMPTY_STRING
        Dim attributeKeys As Object() = Me.f_otherAttributes.keySet().toArray()
        result = Me.f_before
        result = JR.str(result) & JR.str(Me.f_START)
        result = JR.str(result) & " "
        If True Then
        Dim i As Integer = 0
        Do While i < attributeKeys.Length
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
        Dim size As Integer = Me.f_htmlRowsVector.size()
        If True Then
        Dim i As Integer = 0
        Do While i < size
            result = JR.str(result) & JR.str(JR.toString(Me.f_htmlRowsVector.[get](i)))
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

