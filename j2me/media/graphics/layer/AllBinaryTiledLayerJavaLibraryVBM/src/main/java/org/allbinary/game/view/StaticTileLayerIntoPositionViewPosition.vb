' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2006 AllBinary 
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

    Public Class StaticTileLayerIntoPositionViewPosition
        Inherits ViewPosition
        Public Shared f_tiledLayer As Layer
        Public Shared f_layer As AllBinaryLayer

        Shared Sub New()
            StaticTileLayerIntoPositionViewPosition.f_tiledLayer = NullLayer.getInstance()
            StaticTileLayerIntoPositionViewPosition.f_layer = AllBinaryLayer.f_NULL_ALLBINARY_LAYER
        End Sub
    

        Public Sub New()
            MyBase.New(0, 0, 0)
        
        End Sub
    

        Public Overloads Overrides Function getX() As Integer
        Return MyBase.getX() - StaticTileLayerIntoPositionViewPosition.f_tiledLayer.getXP()
        End Function
    

        Public Overloads Overrides Function getY() As Integer
        Return MyBase.getY() - StaticTileLayerIntoPositionViewPosition.f_tiledLayer.getYP()
        End Function
    

        Public Overloads Overrides Function getZ() As Integer
        Return MyBase.getZ() - StaticTileLayerIntoPositionViewPosition.f_tiledLayer.getZP()
        End Function
    

        Public Shared Overloads Sub setTiledLayer(ByVal tiledLayer As AllBinaryTiledLayer)
        StaticTileLayerIntoPositionViewPosition.f_tiledLayer = tiledLayer
        End Sub
    End Class

End Namespace

