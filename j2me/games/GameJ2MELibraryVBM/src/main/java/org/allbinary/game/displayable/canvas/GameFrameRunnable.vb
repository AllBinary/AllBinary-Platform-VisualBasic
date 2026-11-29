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

    Public Class GameFrameRunnable
        Inherits GameRunnable
        Public f_logUtil As LogUtil
        Public f_gameTickDisplayInfoSingleton As GameTickDisplayInfoSingleton
        Public f_allBinaryGameCanvas As AllBinaryGameCanvas
        Public f_gameTickTimeDelayHelper As GameTickTimeDelayHelper

        Private Sub jfields_GameFrameRunnable()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_gameTickDisplayInfoSingleton = GameTickDisplayInfoSingleton.getInstance()
            Me.f_gameTickTimeDelayHelper = GameTickTimeDelayHelperFactory.getInstance()
        End Sub
    

        Public Sub New(ByVal allBinaryGameCanvas As AllBinaryGameCanvas)
            Me.jfields_GameFrameRunnable()
        Me.f_allBinaryGameCanvas = allBinaryGameCanvas
        End Sub
    

        Public Overloads Overrides Sub run()
        Try
            Dim allBinaryGameCanvas As AllBinaryGameCanvas = Me.f_allBinaryGameCanvas
            allBinaryGameCanvas.getLoopTimeHelperP().setStartTime(Me.f_gameTickTimeDelayHelper.setStartTime())
            Me.f_gameTickDisplayInfoSingleton.update()
            allBinaryGameCanvas.processGame()
            If (Not (allBinaryGameCanvas.isRunning())) OrElse allBinaryGameCanvas.isPaused() Then
                allBinaryGameCanvas.notifyDonePainting()
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings.f_EXCEPTION, Me, commonStrings.f_RUN, e)
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

End Namespace

