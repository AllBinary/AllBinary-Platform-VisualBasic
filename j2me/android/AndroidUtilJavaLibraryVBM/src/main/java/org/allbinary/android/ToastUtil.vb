' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class ToastUtil
        Public f_logUtil As LogUtil
        Public Shared f_instance As ToastUtil

        Shared Sub New()
            ToastUtil.f_instance = New ToastUtil()
        End Sub

        Public Sub New()
            Me.jfields_ToastUtil()
        End Sub

        Private Sub jfields_ToastUtil()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As ToastUtil
        Return ToastUtil.f_instance
        End Function
    

        Public Overridable Overloads Sub makeToast(ByVal view As View, ByVal context As Context, ByVal message As String, ByVal time As Integer)
        view.post(New MakeToast(context, message, time))
        End Sub
    End Class

    Public Class MakeToast
        Implements Runnable
        Public f_context As Context
        Public f_string As String
        Public f_time As Integer
        

        Public Sub New(ByVal context As Context, ByVal string_ As String, ByVal time As Integer)
            Me.f_context = context
            Me.f_string = string_
            Me.f_time = time
        End Sub
        

        Public Overridable Overloads Sub run()
            Dim logUtil_ As LogUtil = LogUtil.getInstance()
            Try
                Toast.makeText(Me.f_context, Me.f_string, Me.f_time).show()
            Catch jex1 As System.Exception
                Dim jt1 As Object = JR.throwable(jex1)
                If TypeOf jt1 Is JException Then
                    Dim e As JException = jt1
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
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

