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

    Public Class SecondaryThreadPool
        Inherits ThreadPool
        Public Shared f_instance As ThreadPool

        Shared Sub New()
            SecondaryThreadPool.f_instance = New SecondaryThreadPool("Secondary", 1, ThreadPool.f_NORMAL_PRIORITY)
        End Sub
    

        Public Shared Overloads Function getInstance() As ThreadPool
        Return SecondaryThreadPool.f_instance
        End Function
    

        Public Sub New(ByVal poolName As String, ByVal numThreads As Integer, ByVal priority As Integer)
            MyBase.New(poolName, numThreads, priority)
        
        End Sub
    

        Public Overloads Overrides Sub runTask(ByVal task As Runnable)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(StringUtil.getInstance().toString(task)).appendlong(JSystem.currentTimeMillis())), Me, Me.f_threadPoolStrings.f_ADD_TASK)
        MyBase.runTask(task)
        End Sub
    

        Public Overloads Overrides Sub startTask(ByVal task As Runnable)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(Me.f_threadPoolStrings.f_START_TASK).append(StringUtil.getInstance().toString(task)).appendlong(JSystem.currentTimeMillis())), Me, Me.f_commonStrings.f_RUN)
        End Sub
    

        Public Overloads Overrides Sub completedTask(ByVal task As Runnable)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(Me.f_threadPoolStrings.f_COMPLETE_TASK).append(StringUtil.getInstance().toString(task)).appendlong(JSystem.currentTimeMillis())), Me, Me.f_commonStrings.f_RUN)
        End Sub
    End Class

End Namespace

