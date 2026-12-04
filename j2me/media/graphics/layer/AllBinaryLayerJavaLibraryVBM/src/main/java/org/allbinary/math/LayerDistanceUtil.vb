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

    Public Class LayerDistanceUtil
        Public f_mathUtil As MathUtil
        Public Shared f_instance As LayerDistanceUtil

        Shared Sub New()
            LayerDistanceUtil.f_instance = New LayerDistanceUtil()
        End Sub

        Public Sub New()
            Me.jfields_LayerDistanceUtil()
        End Sub

        Private Sub jfields_LayerDistanceUtil()
            Me.f_mathUtil = MathUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As LayerDistanceUtil
        Return LayerDistanceUtil.f_instance
        End Function
    

        Public Overridable Overloads Function getDistance(ByVal layerInterface_ As AllBinaryLayer, ByVal layerInterface2 As AllBinaryLayer) As Integer
        Dim dx As Integer = (layerInterface_.getXP() + layerInterface_.getHalfWidth()) - (layerInterface2.getXP() + layerInterface2.getHalfWidth())
        Dim dy As Integer = (layerInterface_.getYP() + layerInterface_.getHalfHeight()) - (layerInterface2.getYP() + layerInterface2.getHalfHeight())
        Return Me.f_mathUtil.sqrt((dx * dx) + (dy * dy))
        End Function
    

        Public Overridable Overloads Function getDistance3D(ByVal layerInterface_ As AllBinaryLayer, ByVal layerInterface2 As AllBinaryLayer) As Integer
        Dim dx As Integer = (layerInterface_.getXP() + layerInterface_.getHalfWidth()) - (layerInterface2.getXP() + layerInterface2.getHalfWidth())
        Dim dy As Integer = (layerInterface_.getYP() + layerInterface_.getHalfHeight()) - (layerInterface2.getYP() + layerInterface2.getHalfHeight())
        Dim dz As Integer = (layerInterface_.getZP() + layerInterface_.getHalfDepth()) - (layerInterface2.getZP() + layerInterface2.getHalfDepth())
        Return Me.f_mathUtil.sqrt(((dx * dx) + (dy * dy)) + (dz * dz))
        End Function
    

        Public Overridable Overloads Function getDistanceAt(ByVal layerInterface_ As AllBinaryLayer, ByVal point As GPoint) As Integer
        Dim dx As Integer = layerInterface_.getXP() - point.getX()
        Dim dy As Integer = layerInterface_.getYP() - point.getY()
        Return Me.f_mathUtil.sqrt((dx * dx) + (dy * dy))
        End Function
    End Class

End Namespace

