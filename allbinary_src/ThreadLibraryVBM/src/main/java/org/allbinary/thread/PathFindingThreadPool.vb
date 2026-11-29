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

    Public Class PathFindingThreadPool
        Inherits ThreadPool
        Public Shared f_instance As ThreadPool

        Shared Sub New()
            PathFindingThreadPool.f_instance = New PathFindingThreadPool("PathFinding", 1, 1)
        End Sub
    

        Public Shared Overloads Function getInstance() As ThreadPool
        Return PathFindingThreadPool.f_instance
        End Function
    

        Public Sub New(ByVal poolName As String, ByVal numThreads As Integer, ByVal priority As Integer)
            MyBase.New(poolName, numThreads, ThreadPool.f_NORMAL_PRIORITY)
        
        End Sub
    

        Public Overloads Overrides Sub runTaskWithPriority(ByVal task As PriorityRunnable)
        MyBase.runTaskWithPriority(task)
        End Sub
    

        Public Overloads Overrides Sub runTask(ByVal task As Runnable)
        MyBase.runTask(task)
        End Sub
    

        Public Overloads Overrides Sub startTask(ByVal task As Runnable)
        End Sub
    

        Public Overloads Overrides Sub completedTask(ByVal task As Runnable)
        End Sub
    End Class

End Namespace

