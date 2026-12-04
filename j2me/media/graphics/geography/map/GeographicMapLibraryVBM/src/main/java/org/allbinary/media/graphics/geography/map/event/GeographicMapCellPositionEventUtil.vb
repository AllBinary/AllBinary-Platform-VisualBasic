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

    Public Class GeographicMapCellPositionEventUtil
        Public f_geographicMapCellPositionEvent As GeographicMapCellPositionEvent
        Public f_geographicMapCellPositionEventHandler As GeographicMapCellPositionEventHandler

        Private Sub jfields_GeographicMapCellPositionEventUtil()
            Me.f_geographicMapCellPositionEventHandler = GeographicMapCellPositionEventHandler.getInstance()
        End Sub
    

        Public Sub New(ByVal anyType As Object)
            Me.jfields_GeographicMapCellPositionEventUtil()
        Me.f_geographicMapCellPositionEvent = New GeographicMapCellPositionEvent(anyType, CellPositionFactory.getInstance().f_NONE)
        End Sub
    

        Public Overridable Overloads Sub update(ByVal geographicMapCellPositionTracking_ As GeographicMapCellPositionTracking)
        Me.f_geographicMapCellPositionEvent.setGeographicMapCellPosition(geographicMapCellPositionTracking_.getCurrentGeographicMapCellPosition())
        Me.f_geographicMapCellPositionEventHandler.fireEvent(Me.f_geographicMapCellPositionEvent)
        End Sub
    

        Public Overridable Overloads Sub remove(ByVal geographicMapCellPositionTracking_ As GeographicMapCellPositionTracking)
        Me.f_geographicMapCellPositionEvent.setGeographicMapCellPosition(geographicMapCellPositionTracking_.getCurrentGeographicMapCellPosition())
        Me.f_geographicMapCellPositionEventHandler.fireRemoveEvent(Me.f_geographicMapCellPositionEvent)
        End Sub
    End Class

End Namespace

