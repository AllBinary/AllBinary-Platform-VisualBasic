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

    Public Class ProfilingRefreshHelper
        Inherits AndroidGameStatistics
        Public f_firstTime As Boolean
        Public f_bestFrameProcessingTime As Integer
        Public f_worstFrameProcessingTime As Integer
        Public f_frameProcessingTimeElapsed As Long
        Public Shared f_instance As ProfilingRefreshHelper

        Shared Sub New()
            ProfilingRefreshHelper.f_instance = New ProfilingRefreshHelper()
        End Sub

        Private Sub jfields_ProfilingRefreshHelper()
            Me.f_firstTime = True
        End Sub
    

        Public Shared Overloads Function getInstance() As AndroidGameStatistics
        Return ProfilingRefreshHelper.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_ProfilingRefreshHelper()
        End Sub
    

        Public Overloads Overrides Sub initView(ByVal view As View)
        MyBase.initView(view)
        Me.f_frameProcessingTimeElapsed = Me.getTimeDelayHelper().getStartTime()
        Me.f_bestFrameProcessingTime = JInteger.f_MAX_VALUE
        Me.f_worstFrameProcessingTime = 0
        End Sub
    

        Public Overloads Overrides Sub nextFrame()
        Me.f_frameProcessingTimeElapsed = JSystem.currentTimeMillis() - Me.f_frameProcessingTimeElapsed
        If Me.f_firstTime <> True Then
            If Me.f_frameProcessingTimeElapsed > Me.f_worstFrameProcessingTime Then
            Me.f_worstFrameProcessingTime = CInt(Me.f_frameProcessingTimeElapsed)
            End If
            If Me.f_frameProcessingTimeElapsed < Me.f_bestFrameProcessingTime Then
            Me.f_bestFrameProcessingTime = CInt(Me.f_frameProcessingTimeElapsed)
            End If
        Else
            Me.f_firstTime = False
        End If
        MyBase.nextFrame()
        End Sub
    

        Public Overrides Function ToString() As String
        Return JR.toString(New StringMaker().append(MyBase.ToString()).append(" Worst: ").appendint(Me.f_worstFrameProcessingTime).append(" Best: ").appendint(Me.f_bestFrameProcessingTime))
        End Function
    End Class

End Namespace

