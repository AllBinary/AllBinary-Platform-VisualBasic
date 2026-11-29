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

    Public Class GameRunnable
        Implements Runnable
        Public f_WAIT As Integer
        Public f_FAST As Integer
        Public f_waitInMillis As Long

        Private Sub jfields_GameRunnable()
            Me.f_WAIT = 240
            Me.f_FAST = 60
            Me.f_waitInMillis = CLng(Me.f_WAIT)
        End Sub
    

        Public Sub New()
            Me.jfields_GameRunnable()
        End Sub
    

        Public Overridable Overloads Sub run()
        DisplayInfoSingleton.getInstance().process()
        End Sub
    

        Public Overridable Overloads Sub processLoopSleep()
        Thread.sleep(Me.f_waitInMillis)
        End Sub

        Private Sub jimpl_Runnable_run_1() Implements Runnable.run
            Me.run()
        End Sub
    End Class

End Namespace

