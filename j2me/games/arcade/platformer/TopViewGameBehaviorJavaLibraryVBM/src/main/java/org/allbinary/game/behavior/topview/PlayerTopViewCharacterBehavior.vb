' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class PlayerTopViewCharacterBehavior
        Inherits TopViewCharacterBehavior
        Public f_logUtil As LogUtil

        Public Sub New()
            Me.jfields_PlayerTopViewCharacterBehavior()
        End Sub

        Private Sub jfields_PlayerTopViewCharacterBehavior()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Overloads Overrides Sub terrainEvent(ByVal layer_ As AllBinaryLayer, ByVal direction_ As Direction, ByVal x As Integer, ByVal y As Integer, ByVal geographicMapInterfaceArray As BasicGeographicMap(), ByVal geographicMapCellPosition_ As GeographicMapCellPosition)
        TrackingEventHandler.getInstance().fireEvent(TrackingEventCircularStaticPool.getInstance().getNextInstance(layer_))
        End Sub
    

        Public Overloads Overrides Sub terrainMove(ByVal layer_ As AllBinaryLayer, ByVal geographicMapInterfaceArray As BasicGeographicMap(), ByVal x As Integer, ByVal y As Integer)
        Dim basicGeographicMapUtil_ As BasicGeographicMapUtil = BasicGeographicMapUtil.getInstance()
        basicGeographicMapUtil_.setPosition(geographicMapInterfaceArray, x, y)
        End Sub
    

        Public Overloads Sub moveIfOnScreen(ByVal layer_ As AllBinaryLayer, ByVal ax As Integer, ByVal ay As Integer)
        End Sub
    

        Public Overloads Function isTiledLayerMoveable(ByVal terrainTiledLayer As AllBinaryTiledLayer, ByVal x As Integer, ByVal y As Integer) As Boolean
        Return (((terrainTiledLayer.getXP() + DisplayInfoSingleton.getInstance().getLastWidth()) < terrainTiledLayer.getWidth()) OrElse (x < 0)) AndAlso ((terrainTiledLayer.getXP() > 0) OrElse (x > 0))
        End Function
    End Class

End Namespace

