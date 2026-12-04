' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class ThreadObjectUtil
        Public f_NULL_PRIORITY_RUNNABLE As PriorityRunnable
        Public Shared f_instance As ThreadObjectUtil

        Shared Sub New()
            ThreadObjectUtil.f_instance = New ThreadObjectUtil()
        End Sub

        Public Sub New()
            Me.jfields_ThreadObjectUtil()
        End Sub

        Private Sub jfields_ThreadObjectUtil()
            Me.f_NULL_PRIORITY_RUNNABLE = New NullPriorityRunnable()
        End Sub
    

        Public Shared Overloads Function getInstance() As ThreadObjectUtil
        Return ThreadObjectUtil.f_instance
        End Function
    

        Public Overridable Overloads Sub notifyObject(ByVal anyType As Object)
        JR.notify(anyType)
        End Sub
    

        Public Overridable Overloads Sub waitObject(ByVal anyType As Object)
        JR.wait(anyType)
        End Sub
    

        Public Overridable Overloads Sub waitObjectFor(ByVal anyType As Object, ByVal delay As Long)
        TsUtil.getInstance().waitFor(anyType, delay)
        End Sub
    

        Public Overridable Overloads Sub processThread(ByVal runnable_ As Runnable)
        Dim thread_ As Thread = New Thread(runnable_)
        thread_.start()
        End Sub
    End Class

End Namespace

