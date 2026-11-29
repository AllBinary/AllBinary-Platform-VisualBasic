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

    Public Class GeographicMapCellPathHistoryInfo
        Public f_previousGeographicMapCellPosition As GeographicMapCellPosition
        Public f_previousOnPathGeographicMapCellPosition As GeographicMapCellPosition
        Public f_nextUnvisitedOnPathGeographicMapCellPosition As GeographicMapCellPosition
        Public f_nextOnPathGeographicMapCellPosition As GeographicMapCellPosition
        Public f_nextChosenOnPathGeographicMapCellPosition As GeographicMapCellPosition

        Public Sub New()
            Me.jfields_GeographicMapCellPathHistoryInfo()
        End Sub

        Private Sub jfields_GeographicMapCellPathHistoryInfo()
            Me.f_previousGeographicMapCellPosition = SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
            Me.f_previousOnPathGeographicMapCellPosition = SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
            Me.f_nextUnvisitedOnPathGeographicMapCellPosition = SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
            Me.f_nextOnPathGeographicMapCellPosition = SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
            Me.f_nextChosenOnPathGeographicMapCellPosition = SimpleGeographicMapCellPositionFactory.f_NULL_GEOGRAPHIC_MAP_CELL_POSITION
        End Sub
    

        Public Overridable Overloads Function getPreviousGeographicMapCellPosition() As GeographicMapCellPosition
        Return Me.f_previousGeographicMapCellPosition
        End Function
    

        Public Overridable Overloads Sub setPreviousGeographicMapCellPosition(ByVal previousGeographicMapCellPosition As GeographicMapCellPosition)
        Me.f_previousGeographicMapCellPosition = previousGeographicMapCellPosition
        End Sub
    

        Public Overridable Overloads Function getPreviousOnPathGeographicMapCellPosition() As GeographicMapCellPosition
        Return Me.f_previousOnPathGeographicMapCellPosition
        End Function
    

        Public Overridable Overloads Sub setPreviousOnPathGeographicMapCellPosition(ByVal previousOnPathGeographicMapCellPosition As GeographicMapCellPosition)
        Me.f_previousOnPathGeographicMapCellPosition = previousOnPathGeographicMapCellPosition
        End Sub
    

        Public Overridable Overloads Function getNextUnvisitedOnPathGeographicMapCellPosition() As GeographicMapCellPosition
        Return Me.f_nextUnvisitedOnPathGeographicMapCellPosition
        End Function
    

        Public Overridable Overloads Sub setNextUnvisitedOnPathGeographicMapCellPosition(ByVal nextUnvisitedOnPathGeographicMapCellPosition As GeographicMapCellPosition)
        Me.f_nextUnvisitedOnPathGeographicMapCellPosition = nextUnvisitedOnPathGeographicMapCellPosition
        End Sub
    

        Public Overridable Overloads Function getNextOnPathGeographicMapCellPosition() As GeographicMapCellPosition
        Return Me.f_nextOnPathGeographicMapCellPosition
        End Function
    

        Public Overridable Overloads Sub setNextOnPathGeographicMapCellPosition(ByVal nextOnPathGeographicMapCellPosition As GeographicMapCellPosition)
        Me.f_nextOnPathGeographicMapCellPosition = nextOnPathGeographicMapCellPosition
        End Sub
    

        Public Overridable Overloads Function getNextChosenOnPathGeographicMapCellPosition() As GeographicMapCellPosition
        Return Me.f_nextChosenOnPathGeographicMapCellPosition
        End Function
    

        Public Overridable Overloads Sub setNextChosenOnPathGeographicMapCellPosition(ByVal nextChosenOnPathGeographicMapCellPosition As GeographicMapCellPosition)
        Me.f_nextChosenOnPathGeographicMapCellPosition = nextChosenOnPathGeographicMapCellPosition
        End Sub
    End Class

End Namespace

