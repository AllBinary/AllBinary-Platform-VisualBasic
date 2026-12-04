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

    Public Class TitleProgressBarPortionSetProgressRunnable
        Inherits ProgressRunnable
        Public f_logUtil As LogUtil

        Private Sub jfields_TitleProgressBarPortionSetProgressRunnable()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal midletActivity As Activity, ByVal progressCanvas_ As ProgressCanvas)
            MyBase.New(midletActivity, progressCanvas_)
            Me.jfields_TitleProgressBarPortionSetProgressRunnable()
        
        End Sub
    

        Public Overloads Overrides Sub run()
        Try
            Dim progressCanvas_ As AndroidBasicTitleProgressBar = CType(Me.f_progressCanvas, AndroidBasicTitleProgressBar)
            Me.f_midletActivity.onSetProgress(JR.d2i((Me.f_progressCanvas.getValue() + (Me.f_progressCanvas.getMaxValue() / progressCanvas_.getPortion()))), Me.f_progressCanvas.getText())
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

