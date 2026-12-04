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

    Public Class TimedVectorAnimation
        Inherits VectorAnimation
        Public f_timeElapsedHelper As TimeDelayHelper

        Private Sub jfields_TimedVectorAnimation()
            Me.f_timeElapsedHelper = New TimeDelayHelper(200)
        End Sub
    

        Public Sub New(ByVal currentPoints As Integer()()(), ByVal basicColor_ As BasicColor, ByVal animationBehavior_ As AnimationBehavior)
            MyBase.New(currentPoints, basicColor_, animationBehavior_)
            Me.jfields_TimedVectorAnimation()
        
        End Sub
    

        Public Overloads Overrides Sub nextFrame()
        If Me.f_timeElapsedHelper.isTime(GameTickTimeDelayHelperFactory.getInstance().f_startTime) Then
            MyBase.nextFrame()
        End If
        End Sub
    End Class

End Namespace

