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

    Public Class ConcurrentImageLoadingProcessor
        Inherits BaseImageLoadingProcessor
        Public f_logUtil As LogUtil
        Public f_runnable As ABRunnable

        Private Sub jfields_ConcurrentImageLoadingProcessor()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal imageCache_ As ImageCache)
            Me.jfields_ConcurrentImageLoadingProcessor()
        Me.f_runnable = New ImageCacheRunnable(imageCache_)
        End Sub
    

        Public Overloads Overrides Sub runTask()
        If Not (Me.f_runnable.isRunning()) Then
            ImageThreadPool.getInstance().runTask(Me.f_runnable)
        End If
        End Sub
    End Class

    Public Class ImageCacheRunnable
        Inherits ABRunnable
        Public f_imageCache As ImageCache
        

        Public Sub New(ByVal imageCache_ As ImageCache)
            Me.f_imageCache = imageCache_
        End Sub
        

        Public Overridable Overloads Sub run()
            Dim logUtil_ As LogUtil = LogUtil.getInstance()
            Try
                Me.setRunning(True)
                Me.f_imageCache.waitForLoadNow()
                Me.f_imageCache.loadImages()
                Me.f_imageCache.loadRemainingAnimations()
                Me.setRunning(False)
                Dim progressCanvas_ As ProgressCanvas = ProgressCanvasFactory.getInstance()
                If Not (progressCanvas_.f_inProgress) Then
                    progressCanvas_.endFromInitialLazyLoadingComplete()
                End If
            Catch jex1 As System.Exception
                Dim jt1 As Object = JR.throwable(jex1)
                If TypeOf jt1 Is JException Then
                    Dim e As JException = jt1
                Me.setRunning(False)
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                logUtil_.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_RUN, e)
                Else
                    Throw
                End If
            End Try
        End Sub
    End Class

End Namespace

