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

    Public Class SaveHighScoreRunnable
        Implements Runnable
        Public f_progressCanvas As ProgressCanvas
        Public f_isLast As Boolean
        Public f_textBox As HighScoreTextBox

        Private Sub jfields_SaveHighScoreRunnable()
            Me.f_progressCanvas = ProgressCanvasFactory.getInstance()
        End Sub
    

        Public Sub New(ByVal isLast As Boolean, ByVal textBox As HighScoreTextBox)
            Me.jfields_SaveHighScoreRunnable()
        Me.f_isLast = isLast
        Me.f_textBox = textBox
        End Sub
    

        Public Overridable Overloads Sub run()
        Dim logUtil_ As LogUtil = LogUtil.getInstance()
        Try
            If Me.f_isLast Then
                Me.f_textBox.submit()
            Else
                Me.f_textBox.saveHighScore()
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            logUtil_.put(commonStrings_.f_EXCEPTION, Me, "run", e)
            Me.f_progressCanvas.[end]()
            Else
                Throw
            End If
        End Try
        End Sub

        Private Sub jimpl_Runnable_run_1() Implements Runnable.run
            Me.run()
        End Sub
    End Class

End Namespace

