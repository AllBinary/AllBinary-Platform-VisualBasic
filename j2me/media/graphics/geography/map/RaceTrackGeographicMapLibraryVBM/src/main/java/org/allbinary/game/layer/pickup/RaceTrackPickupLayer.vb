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

    Public Class RaceTrackPickupLayer
        Inherits PickupLayer
        Public f_viewPositionEventHandler As ViewPositionEventHandler
        Public Const f_NAME As String = "RaceTrackPickupLayer"

        Private Sub jfields_RaceTrackPickupLayer()
            Me.f_viewPositionEventHandler = ViewPositionEventHandler.getInstance()
        End Sub
    

        Public Sub New()
            MyBase.New(RaceTrackPickupLayer.f_NAME, RemoteInfo.f_REMOTE_INFO, 0, CountedPickedUpLayerInterfaceFactory.f_NULL_COUNTED_PICKUP_LAYER_FACTORY, NullAnimationFactory.getFactoryInstance().getInstance(0), New Rectangle(PointFactory.getInstance().f_ZERO_ZERO, 0, 0), New TileLayerPositionIntoViewPosition())
            Me.jfields_RaceTrackPickupLayer()
        
        End Sub
    

        Public Overridable Overloads Sub setTiledLayer(ByVal tiledLayer As AllBinaryTiledLayer)
        Dim viewPosition_ As TileLayerPositionIntoViewPosition = CType(Me.getViewPosition(), TileLayerPositionIntoViewPosition)
        viewPosition_.setTiledLayer(tiledLayer)
        Me.f_viewPositionEventHandler.addListener(CType(Me, AllBinaryLayer))
        End Sub
    

        Public Overloads Overrides Sub setDestroyed(ByVal destroyed As Boolean)
        MyBase.setDestroyed(destroyed)
        If Me.isDestroyed() Then
            Me.f_viewPositionEventHandler.removeListener(Me)
        End If
        End Sub
    End Class

End Namespace

