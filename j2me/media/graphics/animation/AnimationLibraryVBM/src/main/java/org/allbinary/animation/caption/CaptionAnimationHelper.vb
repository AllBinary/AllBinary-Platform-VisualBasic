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

    Public Class CaptionAnimationHelper
        Inherits CaptionAnimationHelperBase
        Public f_timeHelper As TimeDelayHelper
        Public f_textAnimation As TextAnimation
        Public f_captionAnimation As Animation
        Public f_animation As Animation

        Private Sub jfields_CaptionAnimationHelper()
            Me.f_timeHelper = New TimeDelayHelper(620)
            Me.f_textAnimation = New TextAnimation(StringUtil.getInstance().f_EMPTY_STRING, AnimationBehavior.getInstance())
            Me.f_animation = NullAnimationFactory.getFactoryInstance().getInstance(0)
        End Sub
    

        Public Sub New(ByVal captionAnimation_ As Animation, ByVal captionDx As Integer, ByVal captionDy As Integer, ByVal dx As Integer, ByVal dy As Integer)
            Me.jfields_CaptionAnimationHelper()
        Me.f_captionAnimation = New CaptionAnimation(captionAnimation_, Me.f_textAnimation, captionDx, captionDy, dx, dy)
        End Sub
    

        Public Overloads Overrides Function isShowing() As Boolean
        If JR.same(Me.f_animation, Me.f_captionAnimation) Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overloads Overrides Sub tick()
        If Me.f_timeHelper.isTime(GameTickTimeDelayHelperFactory.getInstance().f_startTime) Then
            Me.f_animation = NullAnimationFactory.getFactoryInstance().getInstance(0)
        End If
        End Sub
    

        Public Overloads Overrides Sub update(ByVal message As String, ByVal basicColor_ As BasicColor)
        Me.f_textAnimation.setBasicColorP(basicColor_)
        Me.f_textAnimation.setText(message)
        Me.f_animation = Me.f_captionAnimation
        Me.f_timeHelper.setStartTimeTNT()
        End Sub
    

        Public Overloads Overrides Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        Me.f_animation.paintXY(graphics_, x, y)
        End Sub
    End Class

End Namespace

