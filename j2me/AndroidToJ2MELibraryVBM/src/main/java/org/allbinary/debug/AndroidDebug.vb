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

    Public Class AndroidDebug
        Implements DebugInterface
        Public f_startTime As Long
        Public f_running As Boolean
        Public f_bufferSize As Integer

        Public Sub New()
            Me.jfields_AndroidDebug()
        End Sub

        Private Sub jfields_AndroidDebug()
            Me.f_startTime = JLong.f_MAX_VALUE
            Me.f_running = False
            Me.f_bufferSize = (32 * 1024) * 1024
        End Sub
    

        Public Overridable Overloads Sub start()
        Me.setStartTime(JSystem.currentTimeMillis())
        Debug.startMethodTracing("trace", Me.f_bufferSize)
        Me.setRunning(True)
        End Sub
    

        Public Overridable Overloads Sub [stop]()
        Me.f_startTime = JLong.f_MAX_VALUE
        Debug.stopMethodTracing()
        Me.setRunning(False)
        End Sub
    

        Public Overridable Overloads Function getMaxTime() As Long
        Return 120000
        End Function
    

        Public Overloads Sub setStartTime(ByVal startTime As Long)
        Me.f_startTime = startTime
        End Sub
    

        Public Overridable Overloads Function getStartTime() As Long
        Return Me.f_startTime
        End Function
    

        Public Overloads Sub setRunning(ByVal running As Boolean)
        Me.f_running = running
        End Sub
    

        Public Overridable Overloads Function isRunning() As Boolean
        Return Me.f_running
        End Function

        Private Sub jimpl_DebugInterface_start_1() Implements DebugInterface.start
            Me.start()
        End Sub

        Private Sub jimpl_DebugInterface_stop_2() Implements DebugInterface.[stop]
            Me.[stop]()
        End Sub

        Private Function jimpl_DebugInterface_getStartTime_3() As Long Implements DebugInterface.getStartTime
            Return Me.getStartTime()
        End Function

        Private Function jimpl_DebugInterface_getMaxTime_4() As Long Implements DebugInterface.getMaxTime
            Return Me.getMaxTime()
        End Function

        Private Function jimpl_DebugInterface_isRunning_5() As Boolean Implements DebugInterface.isRunning
            Return Me.isRunning()
        End Function
    End Class

End Namespace

