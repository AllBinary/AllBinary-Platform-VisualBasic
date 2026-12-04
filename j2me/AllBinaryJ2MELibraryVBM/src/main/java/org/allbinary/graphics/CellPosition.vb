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

    Public Class CellPosition
        Inherits V
        Public f_id As Integer
        Public f_column As Integer
        Public f_row As Integer
    

        Public Sub New(ByVal column As Integer, ByVal row As Integer, ByVal columns As Integer, ByVal rows As Integer)
        Me.f_column = column
        Me.f_row = row
        Me.f_id = (row * columns) + column
        End Sub
    

        Public Overridable Overloads Function getColumn() As Integer
        Return Me.f_column
        End Function
    

        Public Overridable Overloads Function getRow() As Integer
        Return Me.f_row
        End Function
    

        Public Overrides Function ToString() As String
        Return CellPosition.toStringColRow(Me.getColumn(), Me.getRow())
        End Function
    

        Public Shared Overloads Function toStringCellPosition(ByVal basicGeographicMapCellPosition As CellPosition) As String
        Return CellPosition.toStringColRow(basicGeographicMapCellPosition.getColumn(), basicGeographicMapCellPosition.getRow())
        End Function
    

        Public Shared Overloads Function toStringColRow(ByVal i_column As Integer, ByVal i_row As Integer) As String
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
        stringBuffer.append(commonSeps_.f_PARENTHESIS_OPEN)
        stringBuffer.appendint(i_column)
        stringBuffer.append(commonSeps_.f_COMMA)
        stringBuffer.appendint(i_row)
        stringBuffer.append(commonSeps_.f_PARENTHESIS_CLOSE)
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overloads Overrides Function getId() As Integer
        Return Me.f_id
        End Function
    End Class

End Namespace

