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

    Public Class TouchButtonLocationHelper
        Public f_totalColumns As Integer
        Public f_totalRows As Integer
        Public f_columnsRemainder As Integer
        Public f_rowsRemainder As Integer
        Public f_columnsRemainderHalf As Integer
        Public f_rowsRemainderHalf As Integer
    

        Public Sub New()
        Dim buttonSize As Integer = CommonButtons.getInstance().f_STANDARD_BUTTON_SIZE
        Dim displayInfo As DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
        Me.f_totalColumns = JMath.round((CSng(displayInfo.getLastWidth())) / buttonSize)
        Me.f_totalRows = JMath.round((CSng(displayInfo.getLastHeight())) / buttonSize)
        Me.f_columnsRemainder = displayInfo.getLastWidth() Mod buttonSize
        Me.f_columnsRemainderHalf = (Me.f_columnsRemainder >> 1)
        Me.f_rowsRemainder = displayInfo.getLastHeight() Mod buttonSize
        Me.f_rowsRemainderHalf = (Me.f_rowsRemainder >> 1)
        End Sub
    

        Public Overridable Overloads Function getTotalColumns() As Integer
        Return Me.f_totalColumns
        End Function
    

        Public Overridable Overloads Function getTotalRows() As Integer
        Return Me.f_totalRows
        End Function
    

        Public Overridable Overloads Function getColumnsRemainder() As Integer
        Return Me.f_columnsRemainder
        End Function
    

        Public Overridable Overloads Function getRowsRemainder() As Integer
        Return Me.f_rowsRemainder
        End Function
    

        Public Overridable Overloads Function getColumnsRemainderHalf() As Integer
        Return Me.f_columnsRemainderHalf
        End Function
    

        Public Overridable Overloads Function getRowsRemainderHalf() As Integer
        Return Me.f_rowsRemainderHalf
        End Function
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("totalColumns: ")
        stringBuffer.appendint(Me.f_totalColumns)
        stringBuffer.append(" totalRows: ")
        stringBuffer.appendint(Me.f_totalRows)
        stringBuffer.append(" columnsRemainder: ")
        stringBuffer.appendint(Me.f_columnsRemainder)
        stringBuffer.append(" rowsRemainder: ")
        stringBuffer.appendint(Me.f_rowsRemainder)
        stringBuffer.append(" columnsRemainderHalf: ")
        stringBuffer.appendint(Me.f_columnsRemainderHalf)
        stringBuffer.append(" rowsRemainderHalf: ")
        stringBuffer.appendint(Me.f_rowsRemainderHalf)
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

