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

    Public Class Grid
        Public f_grid As GPoint
        Public f_isGridOn As Boolean
        Public f_isGridPossible As Boolean
        Public f_zoom As Integer
        Public f_isChanged As Boolean

        Private Sub jfields_Grid()
            Me.f_isGridOn = True
            Me.f_isGridPossible = False
            Me.f_zoom = 3
            Me.f_isChanged = True
        End Sub
    

        Public Sub New()
            Me.jfields_Grid()
        End Sub
    

        Public Sub New(ByVal grid_ As Grid)
            Me.jfields_Grid()
        Me.f_grid = grid_.f_grid
        Me.showGrid(grid_.f_isGridOn)
        Me.f_isGridPossible = grid_.f_isGridPossible
        Me.setZoom(grid_.getZoom())
        End Sub
    

        Public Overridable Overloads Function isGridOn() As Boolean
        Return Me.f_isGridOn
        End Function
    

        Public Overridable Overloads Function isGridPossible() As Boolean
        Return Me.f_isGridPossible
        End Function
    

        Public Overridable Overloads Function getGrid() As GPoint
        Return Me.f_grid
        End Function
    

        Public Overridable Overloads Function getZoom() As Integer
        Return Me.f_zoom
        End Function
    

        Public Overridable Overloads Sub showGrid(ByVal value As Boolean)
        Me.f_isGridOn = value
        End Sub
    

        Public Overridable Overloads Sub setZoom(ByVal zoom As Integer)
        Me.f_zoom = zoom
        If Me.f_zoom < 1 Then
            zoom = 1
        End If
        Me.f_isChanged = True
        End Sub
    End Class

End Namespace

