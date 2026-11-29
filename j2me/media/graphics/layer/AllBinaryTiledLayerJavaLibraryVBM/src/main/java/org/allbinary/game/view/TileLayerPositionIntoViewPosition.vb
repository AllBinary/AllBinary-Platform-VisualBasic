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

    Public Class TileLayerPositionIntoViewPosition
        Inherits ViewPosition
        Public f_tiledLayer As Layer

        Private Sub jfields_TileLayerPositionIntoViewPosition()
            Me.f_tiledLayer = NullLayer.getInstance()
        End Sub
    

        Public Sub New()
            MyBase.New(0, 0, 0)
            Me.jfields_TileLayerPositionIntoViewPosition()
        
        End Sub
    

        Public Overloads Overrides Function getX() As Integer
        Return MyBase.getX() - Me.f_tiledLayer.getXP()
        End Function
    

        Public Overloads Overrides Function getY() As Integer
        Return MyBase.getY() - Me.f_tiledLayer.getYP()
        End Function
    

        Public Overloads Overrides Function getZ() As Integer
        Return MyBase.getZ() - Me.f_tiledLayer.getZP()
        End Function
    

        Public Overridable Overloads Sub setTiledLayer(ByVal tiledLayer As AllBinaryTiledLayer)
        Me.f_tiledLayer = tiledLayer
        End Sub
    End Class

End Namespace

