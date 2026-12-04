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

    Public Class RunAtEndAnimationListener
        Implements AnimationListenerInterface
        Public f_runnable As Runnable
    

        Public Sub New(ByVal runnable_ As Runnable)
        Me.f_runnable = runnable_
        End Sub
    

        Public Overridable Overloads Sub onPlatformAnimationStart()
        End Sub
    

        Public Overridable Overloads Sub onPlatformAnimationEnd()
        End Sub
    

        Public Overridable Overloads Sub onPlatformAnimationRepeat()
        End Sub

        Private Sub jimpl_AnimationListenerInterface_onPlatformAnimationStart_1() Implements AnimationListenerInterface.onPlatformAnimationStart
            Me.onPlatformAnimationStart()
        End Sub

        Private Sub jimpl_AnimationListenerInterface_onPlatformAnimationEnd_2() Implements AnimationListenerInterface.onPlatformAnimationEnd
            Me.onPlatformAnimationEnd()
        End Sub

        Private Sub jimpl_AnimationListenerInterface_onPlatformAnimationRepeat_3() Implements AnimationListenerInterface.onPlatformAnimationRepeat
            Me.onPlatformAnimationRepeat()
        End Sub
    End Class

End Namespace

