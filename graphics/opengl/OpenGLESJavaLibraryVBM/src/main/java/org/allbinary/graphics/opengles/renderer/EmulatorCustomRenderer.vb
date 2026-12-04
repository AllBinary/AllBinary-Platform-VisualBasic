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

    Public Class EmulatorCustomRenderer
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_renderStrings As RendererStrings

        Public Sub New()
            Me.jfields_EmulatorCustomRenderer()
        End Sub

        Private Sub jfields_EmulatorCustomRenderer()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_renderStrings = RendererStrings.getInstance()
        End Sub
    

        Public Overridable Overloads Sub onSurfaceCreated(ByVal gl_ As GL10, ByVal eglConfig_ As EGLConfig)
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_renderStrings.f_ON_SURFACE_CREATED)
        Dim initEmulatorFactory_ As InitEmulatorFactory = InitEmulatorFactory.getInstance()
        If Not (initEmulatorFactory_.isInitEmulator()) Then
            Try
                Dim WAIT_FOR_EMULATOR As String = "Waiting on Emulator Initialization"
                Do While Not (initEmulatorFactory_.isInitEmulator())
                    PreLogUtil.put(WAIT_FOR_EMULATOR, Me, Me.f_renderStrings.f_ON_SURFACE_CREATED)
                    Thread.sleep(180)
                jcontinue1:
                Loop
                jbreak1:
            Catch jex1 As System.Exception
                Dim jt1 As Object = JR.throwable(jex1)
                If TypeOf jt1 Is JException Then
                    Dim e As JException = jt1
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_renderStrings.f_ON_SURFACE_CREATED, e)
                Else
                    Throw
                End If
            End Try
        End If
        End Sub
    End Class

End Namespace

