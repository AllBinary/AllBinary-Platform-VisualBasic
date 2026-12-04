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

    Public Class CaptionIndexedAnimation
        Inherits IndexedAnimation
        Public f_animationInterface As Animation
        Public f_movieIndexedAnimationInterface As IndexedAnimation
        Public f_captionDx As Integer
        Public f_captionDy As Integer
        Public f_dx As Integer
        Public f_dy As Integer
        Public f_time As Integer
        Public f_END_EVENT As AllBinaryEventObject
        Public f_timeDelayHelper As TimeDelayHelper
        Public f_player As Player
    

        Public Sub New(ByVal animationInterface_ As Animation, ByVal movieIndexedAnimationInterface As IndexedAnimation, ByVal player_ As Player, ByVal captionDx As Integer, ByVal captionDy As Integer, ByVal dx As Integer, ByVal dy As Integer, ByVal time As Integer, ByVal animationBehavior_ As AnimationBehavior)
            MyBase.New(animationBehavior_)
        
        Me.f_animationInterface = animationInterface_
        Me.f_movieIndexedAnimationInterface = movieIndexedAnimationInterface
        Me.f_captionDx = captionDx
        Me.f_captionDy = captionDy
        Me.f_dx = dx
        Me.f_dy = dy
        Me.f_time = time
        Me.f_END_EVENT = New AllBinaryEventObject(Me)
        Dim timePerFrame As Integer = Me.f_time \ Me.getSize()
        Me.f_timeDelayHelper = New TimeDelayHelper(timePerFrame)
        Me.f_player = player_
        Me.f_player.start()
        End Sub
    

        Public Overloads Overrides Sub nextFrame()
        If Me.f_timeDelayHelper.isTime(GameTickTimeDelayHelperFactory.getInstance().f_startTime) Then
            Me.f_movieIndexedAnimationInterface.nextFrame()
        End If
        If Me.isLastFrame() Then
            AnimationEventHandler.getInstance().fireEvent(Me.f_END_EVENT)
        End If
        End Sub
    

        Public Overloads Overrides Function isLastFrame() As Boolean
        If Me.f_movieIndexedAnimationInterface.getFrame() = (Me.getSize() - 1) Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overloads Overrides Sub previousFrame()
        Me.f_movieIndexedAnimationInterface.previousFrame()
        End Sub
    

        Public Overloads Overrides Sub setFrame(ByVal index As Integer)
        Me.f_movieIndexedAnimationInterface.setFrame(index)
        End Sub
    

        Public Overloads Overrides Function getFrame() As Integer
        Return Me.f_movieIndexedAnimationInterface.getFrame()
        End Function
    

        Public Overloads Overrides Function getSize() As Integer
        Return Me.f_movieIndexedAnimationInterface.getSize()
        End Function
    

        Public Overloads Overrides Sub setSequence(ByVal sequence As Integer())
        End Sub
    

        Public Overloads Overrides Function getSequence() As Integer()
        Return PrimitiveIntUtil.getArrayInstance()
        End Function
    

        Public Overloads Overrides Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        Me.f_animationInterface.paintXY(graphics_, x + Me.f_captionDx, y + Me.f_captionDy)
        Me.f_movieIndexedAnimationInterface.paintXY(graphics_, (x + Me.f_captionDx) + Me.f_dx, (y + Me.f_captionDy) + Me.f_dy)
        End Sub
    

        Public Overloads Overrides Sub paintThreedXYZ(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
        Me.f_animationInterface.paintThreedXYZ(graphics_, x + Me.f_captionDx, y + Me.f_captionDy, z)
        Me.f_movieIndexedAnimationInterface.paintThreedXYZ(graphics_, (x + Me.f_captionDx) + Me.f_dx, (y + Me.f_captionDy) + Me.f_dy, z)
        End Sub
    End Class

End Namespace

