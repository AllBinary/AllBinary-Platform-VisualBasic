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

    Public Class HideVirtualKeyboardRunnable
        Implements Runnable
        Public f_logUtil As LogUtil
        Public f_activity As Activity

        Private Sub jfields_HideVirtualKeyboardRunnable()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal activity As Activity)
            Me.jfields_HideVirtualKeyboardRunnable()
        Me.f_activity = activity
        End Sub
    

        Public Overridable Overloads Sub run()
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Try
            Dim inputMethodManager As InputMethodManager = CType(Me.f_activity.getSystemService(Context.f_INPUT_METHOD_SERVICE), InputMethodManager)
            Dim viewCompositeInterface_ As ViewCompositeInterface = CType(Me.f_activity, ViewCompositeInterface)
            If viewCompositeInterface_ Is Nothing Then
                ForcedLogUtil.log("Activity Null", Me)
            End If
            Dim view As View = viewCompositeInterface_.getView()
            If view.getWindowToken() Is Nothing Then
                Me.f_logUtil.putF("Unable to hide virtual keyboard as window token is null - This usually happens during loading when the view is not attached to a window", Me, commonStrings_.f_RUN)
                Return
            End If
            Dim token As IBinder = view.getWindowToken()
            inputMethodManager.hideSoftInputFromWindow(token, 0)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_RUN, e)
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

