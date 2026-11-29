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

    Public Class BasicLayerPlacement
        Public f_layerType As LayerPlacementType
        Public f_width As Integer
        Public f_height As Integer
    

        Public Sub New(ByVal layerType As LayerPlacementType, ByVal width As Integer, ByVal height As Integer)
        Me.f_layerType = layerType
        Me.f_width = width
        Me.f_height = height
        End Sub
    

        Public Overridable Overloads Function getWidth() As Integer
        Return Me.f_width
        End Function
    

        Public Overridable Overloads Function getHeight() As Integer
        Return Me.f_height
        End Function
    

        Public Overridable Overloads Function getLayerType() As LayerPlacementType
        Return Me.f_layerType
        End Function
    

        Public Overridable Overloads Sub setLayerType(ByVal layerType As LayerPlacementType)
        Me.f_layerType = layerType
        End Sub
    End Class

End Namespace

