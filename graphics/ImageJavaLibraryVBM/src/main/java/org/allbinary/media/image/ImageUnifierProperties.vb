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

    Public Class ImageUnifierProperties
        Public f_rows As Object
        Public f_columns As Object
        Public f_imageUnifierCell As ImageUnifierCell
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getWidth() As Integer
        Return JR.intValue(Me.getColumns()) * Me.getImageUnifierCell().getWidth().intValue()
        End Function
    

        Public Overridable Overloads Function getHeight() As Integer
        Return JR.intValue(Me.getRows()) * Me.getImageUnifierCell().getHeight().intValue()
        End Function
    

        Public Overridable Overloads Function getRows() As Object
        Return Me.f_rows
        End Function
    

        Public Overridable Overloads Sub setRows(ByVal rows As Object)
        Me.f_rows = rows
        End Sub
    

        Public Overridable Overloads Function getColumns() As Object
        Return Me.f_columns
        End Function
    

        Public Overridable Overloads Sub setColumns(ByVal columns As Object)
        Me.f_columns = columns
        End Sub
    

        Public Overridable Overloads Function getImageUnifierCell() As ImageUnifierCell
        Return Me.f_imageUnifierCell
        End Function
    

        Public Overridable Overloads Sub setImageUnifierCell(ByVal imageUnifierCell_ As ImageUnifierCell)
        Me.f_imageUnifierCell = imageUnifierCell_
        End Sub
    End Class

End Namespace

