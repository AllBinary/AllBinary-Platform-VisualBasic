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

    Public Class ProgressMidlet
        Inherits AllBinaryMidlet
        Public f_logUtil As LogUtil
        Public f_abeClientInformation As AbeClientInformationInterface

        Private Sub jfields_ProgressMidlet()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal clientInformationFactory_ As ClientInformationFactory)
            Me.jfields_ProgressMidlet()
        Me.preInit()
        Me.f_abeClientInformation = clientInformationFactory_.getInstance()
        End Sub
    

        Public Overridable Overloads Sub preInit()
        End Sub
    

        Public Overridable Overloads Sub exitProgress(ByVal isProgress As Boolean)
        Dim processor_ As Processor = MidletExitProcessorFactory.getInstance().getExitInstance(Me)
        Try
            Dim primaryThreadPool_ As ThreadPool = PrimaryThreadPool.getInstance()
            Dim runnable_ As Runnable = New ExitRunnable(Me, processor_, isProgress)
            primaryThreadPool_.runTask(runnable_)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "exit", e)
            Try
                processor_.process()
            Catch jex2 As System.Exception
                Dim jt2 As Object = JR.throwable(jex2)
                If TypeOf jt2 Is JException Then
                    Dim e2 As JException = jt2
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "exit", e)
                Else
                    Throw
                End If
            End Try
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

End Namespace

