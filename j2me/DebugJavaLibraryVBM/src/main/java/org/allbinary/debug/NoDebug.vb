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

    Public Class NoDebug
        Implements DebugInterface
        Public Shared f_SINGLETON As DebugInterface

        Shared Sub New()
            NoDebug.f_SINGLETON = New NoDebug()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As DebugInterface
        Return NoDebug.f_SINGLETON
        End Function
    

        Public Overridable Overloads Sub start()
        End Sub
    

        Public Overridable Overloads Sub [stop]()
        End Sub
    

        Public Overridable Overloads Function getMaxTime() As Long
        Return 10000
        End Function
    

        Public Overridable Overloads Function getStartTime() As Long
        Return 0
        End Function
    

        Public Overridable Overloads Function isRunning() As Boolean
        Return False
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

