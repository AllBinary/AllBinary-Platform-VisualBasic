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

    Public Class GameCanvasRunnable
        Inherits GameRunnable
        Public f_logUtil As LogUtil
        Public f_gameTickDisplayInfoSingleton As GameTickDisplayInfoSingleton
        Public f_allBinaryGameCanvas As AllBinaryGameCanvas
        Public f_gameTickTimeDelayHelper As GameTickTimeDelayHelper

        Private Sub jfields_GameCanvasRunnable()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_gameTickDisplayInfoSingleton = GameTickDisplayInfoSingleton.getInstance()
            Me.f_gameTickTimeDelayHelper = GameTickTimeDelayHelperFactory.getInstance()
        End Sub
    

        Public Sub New(ByVal allBinaryGameCanvas_ As AllBinaryGameCanvas)
            Me.jfields_GameCanvasRunnable()
        Me.f_allBinaryGameCanvas = allBinaryGameCanvas_
        End Sub
    

        Public Overloads Overrides Sub run()
        Try
            Me.f_allBinaryGameCanvas.getLoopTimeHelperP().setStartTime(Me.f_gameTickTimeDelayHelper.setStartTime())
            Me.f_gameTickDisplayInfoSingleton.update()
            Me.f_allBinaryGameCanvas.processGame()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_RUN, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Sub processLoopSleep()
        Me.f_allBinaryGameCanvas.processLoopSleep()
        End Sub
    End Class

End Namespace

