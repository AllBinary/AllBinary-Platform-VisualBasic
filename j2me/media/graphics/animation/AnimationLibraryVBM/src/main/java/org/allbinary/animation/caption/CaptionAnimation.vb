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

    Public Class CaptionAnimation
        Inherits Animation
        Public f_animationInterface As Animation
        Public f_overlayAnimationInterface As Animation
        Public f_captionDx As Integer
        Public f_captionDy As Integer
        Public f_dx As Integer
        Public f_dy As Integer
    

        Public Sub New(ByVal animationInterface_ As Animation, ByVal overlayAnimationInterface As Animation, ByVal captionDx As Integer, ByVal captionDy As Integer, ByVal dx As Integer, ByVal dy As Integer)
        Me.f_animationInterface = animationInterface_
        Me.f_overlayAnimationInterface = overlayAnimationInterface
        Me.f_captionDx = captionDx
        Me.f_captionDy = captionDy
        Me.f_dx = dx
        Me.f_dy = dy
        End Sub
    

        Public Overloads Overrides Sub nextFrame()
        End Sub
    

        Public Overloads Overrides Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        Me.f_animationInterface.paintXY(graphics_, x + Me.f_captionDx, y + Me.f_captionDy)
        Me.f_overlayAnimationInterface.paintXY(graphics_, (x + Me.f_captionDx) + Me.f_dx, (y + Me.f_captionDy) + Me.f_dy)
        End Sub
    

        Public Overloads Overrides Sub paintThreedXYZ(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
        Me.f_animationInterface.paintThreedXYZ(graphics_, x + Me.f_captionDx, y + Me.f_captionDy, z)
        Me.f_overlayAnimationInterface.paintThreedXYZ(graphics_, (x + Me.f_captionDx) + Me.f_dx, (y + Me.f_captionDy) + Me.f_dy, z)
        End Sub
    End Class

End Namespace

