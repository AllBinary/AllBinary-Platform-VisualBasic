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

    Public Class IconLayer
        Inherits AllBinaryLayer
        Public f_animationInterface As Animation
        Public Shared f_NULL_ICON_LAYER As IconLayer

        Shared Sub New()
            IconLayer.f_NULL_ICON_LAYER = New IconLayer(NullAnimationFactory.getFactoryInstance().getInstance(0), 0, 0)
        End Sub
    

        Public Sub New(ByVal animationInterface_ As Animation, ByVal width As Integer, ByVal height As Integer)
            MyBase.New(StringUtil.getInstance().f_EMPTY_STRING, New Rectangle(PointFactory.getInstance().f_ZERO_ZERO, width, height), ViewPosition.getInstanceD())
        
        Me.f_animationInterface = animationInterface_
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Me.f_animationInterface.paintXY(graphics_, Me.f_x, Me.f_y)
        End Sub
    

        Public Overloads Overrides Sub paintThreed(ByVal graphics_ As Graphics)
        Me.f_animationInterface.paintThreedXYZ(graphics_, Me.f_x, Me.f_y, Me.f_z)
        End Sub
    

        Public Overridable Overloads Function getAnimationInterface() As Animation
        Return Me.f_animationInterface
        End Function
    End Class

End Namespace

