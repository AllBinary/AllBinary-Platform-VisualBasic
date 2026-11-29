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

    Public Class TiledLayerUtil
        Public Shared f_instance As TiledLayerUtil

        Shared Sub New()
            TiledLayerUtil.f_instance = New TiledLayerUtil()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As TiledLayerUtil
        Return TiledLayerUtil.f_instance
        End Function
    

        Public Overridable Overloads Function keepOnBorderdMapX(ByVal terrainTiledLayer As AllBinaryTiledLayer, ByVal x As Integer, ByVal width As Integer, ByVal mapBorderBufferWidth As Integer) As Integer
        Dim newX As Integer = x
        Dim maxRight As Integer = (terrainTiledLayer.getWidth() - width) - mapBorderBufferWidth
        If (x + width) > maxRight Then
            newX = maxRight
        End If
        If x < mapBorderBufferWidth Then
            newX = mapBorderBufferWidth
        End If
        Return newX
        End Function
    

        Public Overridable Overloads Function keepOnBorderdMapY(ByVal terrainTiledLayer As AllBinaryTiledLayer, ByVal y As Integer, ByVal height As Integer, ByVal mapBorderBufferHeight As Integer) As Integer
        Dim newY As Integer = y
        Dim maxBottom As Integer = (terrainTiledLayer.getHeight() - height) - mapBorderBufferHeight
        If (y + height) > maxBottom Then
            newY = maxBottom
        End If
        If y < mapBorderBufferHeight Then
            newY = mapBorderBufferHeight
        End If
        Return newY
        End Function
    

        Public Overridable Overloads Function keepOnMapX(ByVal terrainTiledLayer As AllBinaryTiledLayer, ByVal x As Integer, ByVal width As Integer) As Integer
        Dim newX As Integer = x
        Dim maxRight As Integer = terrainTiledLayer.getWidth() - width
        If x >= maxRight Then
            newX = maxRight
        End If
        If x < 0 Then
            newX = 0
        End If
        Return newX
        End Function
    

        Public Overridable Overloads Function keepOnMapY(ByVal terrainTiledLayer As AllBinaryTiledLayer, ByVal y As Integer, ByVal height As Integer) As Integer
        Dim newY As Integer = y
        Dim maxBottom As Integer = terrainTiledLayer.getHeight() - height
        If y >= maxBottom Then
            newY = maxBottom
        End If
        If y < 0 Then
            newY = 0
        End If
        Return newY
        End Function
    End Class

End Namespace

