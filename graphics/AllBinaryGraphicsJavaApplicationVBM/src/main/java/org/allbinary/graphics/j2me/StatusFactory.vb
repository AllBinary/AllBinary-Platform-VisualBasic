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

    Public Class StatusFactory
        Public f_logUtil As LogUtil
        Public f_SETSTATUS As String
        Public f_STATUS_LABEL As String
        Public Shared f_instance As StatusFactory

        Shared Sub New()
            StatusFactory.f_instance = New StatusFactory()
        End Sub

        Public Sub New()
            Me.jfields_StatusFactory()
        End Sub

        Private Sub jfields_StatusFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_SETSTATUS = "setStatus"
            Me.f_STATUS_LABEL = "Status: "
        End Sub
    

        Public Shared Overloads Function getInstance() As StatusFactory
        Return StatusFactory.f_instance
        End Function
    

        Public Overridable Overloads Sub setStatusNoLog(ByVal status As String)
        MyFrame.f_statusJLabel.setText(status)
        End Sub
    

        Public Overridable Overloads Sub setStatus(ByVal status As String)
        Me.setStatusNoLog(status)
        Me.f_logUtil.putF(JR.str(Me.f_STATUS_LABEL) & JR.str(status), Me, Me.f_SETSTATUS)
        End Sub
    End Class

End Namespace

