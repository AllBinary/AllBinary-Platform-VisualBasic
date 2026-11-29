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

    Public Class GameTickTimeDelayHelper
        Public f_timeDelta As Long
        Public f_startTime As Long
        Public f_lastStartTime As Long
    

        Public Sub New(ByVal startTime As Long)
        Me.f_startTime = startTime
        Me.f_lastStartTime = 0
        End Sub
    

        Public Overridable Overloads Function setStartTime() As Long
        Me.f_startTime = JSystem.currentTimeMillis()
        Return Me.f_startTime
        End Function
    

        Public Overridable Overloads Sub [loop]()
        If Me.f_lastStartTime = JLong.f_MIN_VALUE Then
            Me.f_timeDelta = 0
        Else
            Me.f_timeDelta = JSystem.currentTimeMillis() - Me.f_lastStartTime
        End If
        End Sub
    

        Public Overridable Overloads Function getTimeFromStart() As Long
        Return Me.f_startTime - Me.f_lastStartTime
        End Function
    End Class

End Namespace

