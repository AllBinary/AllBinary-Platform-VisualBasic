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

    Public Class DismissTitleProgressBarRunnable
        Inherits ProgressRunnable
        Public f_logUtil As LogUtil
        Public f_ZOOM_OUT_AND_IN As Integer()

        Private Sub jfields_DismissTitleProgressBarRunnable()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_ZOOM_OUT_AND_IN = New Integer() {TransistionTypes.getInstance().f_ZOOM_OUT, TransistionTypes.getInstance().f_ZOOM_IN}
        End Sub
    

        Public Sub New(ByVal midletActivity As Activity, ByVal progressCanvas_ As ProgressCanvas)
            MyBase.New(midletActivity, progressCanvas_)
            Me.jfields_DismissTitleProgressBarRunnable()
        
        End Sub
    

        Public Overloads Overrides Sub run()
        Try
            Me.f_midletActivity.onDismissProgress(Me.f_ZOOM_OUT_AND_IN)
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

