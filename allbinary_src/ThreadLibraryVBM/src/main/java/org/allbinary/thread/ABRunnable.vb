' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class ABRunnable
        Implements RunnableInterface
        Public f_running As Boolean

        Public Sub New()
            Me.jfields_ABRunnable()
        End Sub

        Private Sub jfields_ABRunnable()
            Me.f_running = False
        End Sub
    

        Public Overridable Overloads Sub setThread(ByVal thread_ As Thread)
        End Sub
    

        Public Overridable Overloads Function isRunning() As Boolean
        Return Me.f_running
        End Function
    

        Public Overridable Overloads Sub setRunning(ByVal running As Boolean)
        Me.f_running = running
        End Sub
    

        Public Overridable Overloads Sub run()
        End Sub
    

        Public Overridable Overloads Function [getType]() As Integer
        Return -1
        End Function

        Private Function jimpl_RunnableInterface_isRunning_1() As Boolean Implements RunnableInterface.isRunning
            Return Me.isRunning()
        End Function

        Private Sub jimpl_RunnableInterface_setRunning_2(ByVal jp0 As Boolean) Implements RunnableInterface.setRunning
            Me.setRunning(jp0)
        End Sub

        Private Sub jimpl_RunnableInterface_setThread_3(ByVal jp0 As Thread) Implements RunnableInterface.setThread
            Me.setThread(jp0)
        End Sub

        Private Sub jimpl_Runnable_run_1() Implements Runnable.run
            Me.run()
        End Sub
    End Class

End Namespace

