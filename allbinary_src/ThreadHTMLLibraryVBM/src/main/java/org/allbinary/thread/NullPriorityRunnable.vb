' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class NullPriorityRunnable
        Implements PriorityRunnable

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getPriority() As Integer
        Return 0
        End Function
    

        Public Overridable Overloads Function isDone() As Boolean
        Return True
        End Function
    

        Public Overridable Overloads Sub reset()
        End Sub
    

        Public Overridable Overloads Sub run()
        End Sub

        Private Function jimpl_PriorityRunnable_getPriority_1() As Integer Implements PriorityRunnable.getPriority
            Return Me.getPriority()
        End Function

        Private Function jimpl_PriorityRunnable_isDone_2() As Boolean Implements PriorityRunnable.isDone
            Return Me.isDone()
        End Function

        Private Sub jimpl_PriorityRunnable_reset_3() Implements PriorityRunnable.reset
            Me.reset()
        End Sub

        Private Sub jimpl_Runnable_run_1() Implements Runnable.run
            Me.run()
        End Sub
    End Class

End Namespace

