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

    Public Class LockablePaintable
        Inherits ItemPaintable
        Public f_animation As Animation
        Public f_lockedIndex As Integer

        Private Sub jfields_LockablePaintable()
            Me.f_animation = FeaturedAnimationInterfaceFactoryInterfaceFactory.getInstance().[get](LockedResources.getInstance().f_LOCKED_DEMO_GAME_FEATURE_RESOURCE).getInstance(0)
        End Sub
    

        Public Sub New(ByVal lockedIndex As Integer)
            Me.jfields_LockablePaintable()
        Me.f_lockedIndex = lockedIndex
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics, ByVal currentIndex As Integer, ByVal x As Integer, ByVal y As Integer)
        If LockedUtil.getInstance().isLocked() AndAlso (currentIndex >= Me.getLockedIndex()) Then
            Me.getAnimation().paintXY(graphics_, x, y)
        End If
        End Sub
    

        Public Overridable Overloads Function getLockedIndex() As Integer
        Return Me.f_lockedIndex
        End Function
    

        Public Overridable Overloads Function getAnimation() As Animation
        Return Me.f_animation
        End Function
    End Class

End Namespace

