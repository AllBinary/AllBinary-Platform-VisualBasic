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

    Public Class GameCanvasPauseRunnable
        Inherits GameRunnable
        Public f_logUtil As LogUtil
        Public f_allBinaryGameCanvas As AllBinaryGameCanvas

        Private Sub jfields_GameCanvasPauseRunnable()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal allBinaryGameCanvas_ As AllBinaryGameCanvas)
            Me.jfields_GameCanvasPauseRunnable()
        Me.f_allBinaryGameCanvas = allBinaryGameCanvas_
        End Sub
    

        Public Overloads Overrides Sub run()
        End Sub
    

        Public Overloads Overrides Sub processLoopSleep()
        Try
            Dim features_ As Features = Features.getInstance()
            Dim isOpenGL As Boolean = features_.isDefault(OpenGLFeatureFactory.getInstance().f_OPENGL)
            If isOpenGL Then
                Me.f_allBinaryGameCanvas.processSleep()
            End If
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
    End Class

End Namespace

