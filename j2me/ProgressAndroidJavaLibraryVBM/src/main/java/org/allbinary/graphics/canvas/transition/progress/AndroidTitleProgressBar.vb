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

    Public Class AndroidTitleProgressBar
        Inherits ProgressCanvas
        Public f_showTitleProgressBarRunnable As ShowTitleProgressBarRunnable
        Public f_dismissTitleProgressBarRunnable As DismissTitleProgressBarRunnable
        Public f_progressDialogPortionSetProgressRunnable As TitleProgressBarPortionSetProgressRunnable
        Public f_progressDialogSetProgressRunnable As TitleProgressBarSetProgressRunnable
        Public f_progressActivity As ProgressActivityInterface
        Public f_portion As Integer

        Private Sub jfields_AndroidTitleProgressBar()
            Me.f_showTitleProgressBarRunnable = New ShowTitleProgressBarRunnable(Me)
            Me.f_dismissTitleProgressBarRunnable = New DismissTitleProgressBarRunnable(Me)
            Me.f_progressDialogPortionSetProgressRunnable = New TitleProgressBarPortionSetProgressRunnable(Me)
            Me.f_progressDialogSetProgressRunnable = New TitleProgressBarSetProgressRunnable(Me)
            Me.f_progressActivity = NullProgressActivity.f_NULL_PROGRESS_ACTIVITY
            Me.f_portion = 0
        End Sub
    

        Public Sub New(ByVal title As String, ByVal backgroundBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor)
            MyBase.New(title, backgroundBasicColor, foregroundBasicColor)
            Me.jfields_AndroidTitleProgressBar()
        
        End Sub
    

        Public Overloads Overrides Sub init(ByVal activity As ProgressActivityInterface)
        Me.f_progressActivity = activity
        End Sub
    

        Public Overridable Overloads Function isInitialized() As Boolean
        If Not JR.same(Me.f_progressActivity, NullProgressActivity.f_NULL_PROGRESS_ACTIVITY) Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overloads Overrides Sub start()
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_START_METHOD_NAME)
            MyBase.start()
            Me.f_progressActivity.runOnUiThread(Me.f_showTitleProgressBarRunnable)
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_START_METHOD_NAME, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Sub [end]()
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_END_METHOD_NAME)
            Me.f_progressActivity.runOnUiThread(Me.f_dismissTitleProgressBarRunnable)
            MyBase.[end]()
        Catch jex6 As System.Exception
            Dim jt6 As Object = JR.throwable(jex6)
            If TypeOf jt6 Is JException Then
                Dim e As JException = jt6
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_END_METHOD_NAME, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Sub addPortion(ByVal value As Integer, ByVal text As String, ByVal index As Integer)
        Try
            MyBase.addPortion(value, text, index)
            Me.f_portion = value
            Me.f_progressActivity.runOnUiThread(Me.f_progressDialogPortionSetProgressRunnable)
        Catch jex7 As System.Exception
            Dim jt7 As Object = JR.throwable(jex7)
            If TypeOf jt7 Is JException Then
                Dim e As JException = jt7
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_ADD_PORTION, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Sub addNormalPortion(ByVal value As Integer, ByVal text As String)
        Try
            MyBase.addNormalPortion(value, text)
            Me.f_portion = value
            Me.f_progressActivity.runOnUiThread(Me.f_progressDialogPortionSetProgressRunnable)
        Catch jex8 As System.Exception
            Dim jt8 As Object = JR.throwable(jex8)
            If TypeOf jt8 Is JException Then
                Dim e As JException = jt8
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_ADD_PORTION, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Sub setValue(ByVal value As Integer)
        Try
            MyBase.setValue(value)
            Me.f_progressActivity.runOnUiThread(Me.f_progressDialogSetProgressRunnable)
        Catch jex9 As System.Exception
            Dim jt9 As Object = JR.throwable(jex9)
            If TypeOf jt9 Is JException Then
                Dim e As JException = jt9
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "setValue", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub waitUntilDisplayed()
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        End Sub
    End Class

    Public Class TitleProgressBarSetProgressRunnable
        Implements Runnable
        Public f_androidTitleProgressBar As AndroidTitleProgressBar
        

        Public Sub New(ByVal androidTitleProgressBar_ As AndroidTitleProgressBar)
            Me.f_androidTitleProgressBar = androidTitleProgressBar_
        End Sub
        

        Public Overloads Overrides Sub run()
            Dim logUtil_ As LogUtil = LogUtil.getInstance()
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Try
                Dim value As Integer = JR.d2i(Me.f_androidTitleProgressBar.getValue())
                Me.f_androidTitleProgressBar.f_progressActivity.onTitleProgressBarSetProgress(value)
            Catch jex1 As System.Exception
                Dim jt1 As Object = JR.throwable(jex1)
                If TypeOf jt1 Is JException Then
                    Dim e As JException = jt1
                logUtil_.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_RUN, e)
                Else
                    Throw
                End If
            End Try
        End Sub

        Private Sub jimpl_Runnable_run_1() Implements Runnable.run
            Me.run()
        End Sub
    End Class

    Public Class TitleProgressBarPortionSetProgressRunnable
        Implements Runnable
        Public f_androidTitleProgressBar As AndroidTitleProgressBar
        

        Public Sub New(ByVal androidTitleProgressBar_ As AndroidTitleProgressBar)
            Me.f_androidTitleProgressBar = androidTitleProgressBar_
        End Sub
        

        Public Overloads Overrides Sub run()
            Dim logUtil_ As LogUtil = LogUtil.getInstance()
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Try
                Dim value As Integer = CInt((Me.f_androidTitleProgressBar.getValue() + (Me.f_androidTitleProgressBar.getMaxValue() / Me.f_androidTitleProgressBar.f_portion)))
                Me.f_androidTitleProgressBar.f_progressActivity.onTitleProgressBarSetProgress(value)
            Catch jex2 As System.Exception
                Dim jt2 As Object = JR.throwable(jex2)
                If TypeOf jt2 Is JException Then
                    Dim e As JException = jt2
                logUtil_.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_RUN, e)
                Else
                    Throw
                End If
            End Try
        End Sub

        Private Sub jimpl_Runnable_run_1() Implements Runnable.run
            Me.run()
        End Sub
    End Class

    Public Class ShowTitleProgressBarRunnable
        Implements Runnable
        Public f_androidTitleProgressBar As AndroidTitleProgressBar
        

        Public Sub New(ByVal androidTitleProgressBar_ As AndroidTitleProgressBar)
            Me.f_androidTitleProgressBar = androidTitleProgressBar_
        End Sub
        

        Public Overloads Overrides Sub run()
            Dim logUtil_ As LogUtil = LogUtil.getInstance()
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Try
                Dim maxValue As Integer = JR.d2i(Me.f_androidTitleProgressBar.getMaxValue())
                Me.f_androidTitleProgressBar.f_progressActivity.onShowTitleProgressBar(maxValue, False)
            Catch jex3 As System.Exception
                Dim jt3 As Object = JR.throwable(jex3)
                If TypeOf jt3 Is JException Then
                    Dim e As JException = jt3
                logUtil_.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_RUN, e)
                Else
                    Throw
                End If
            End Try
        End Sub

        Private Sub jimpl_Runnable_run_1() Implements Runnable.run
            Me.run()
        End Sub
    End Class

    Public Class DismissTitleProgressBarRunnable
        Implements Runnable
        Public f_androidTitleProgressBar As AndroidTitleProgressBar
        

        Public Sub New(ByVal androidTitleProgressBar_ As AndroidTitleProgressBar)
            Me.f_androidTitleProgressBar = androidTitleProgressBar_
        End Sub
        

        Public Overloads Overrides Sub run()
            Dim logUtil_ As LogUtil = LogUtil.getInstance()
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Try
                Me.f_androidTitleProgressBar.f_progressActivity.onDismissTitleProgressBar()
            Catch jex4 As System.Exception
                Dim jt4 As Object = JR.throwable(jex4)
                If TypeOf jt4 Is JException Then
                    Dim e As JException = jt4
                logUtil_.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_RUN, e)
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

