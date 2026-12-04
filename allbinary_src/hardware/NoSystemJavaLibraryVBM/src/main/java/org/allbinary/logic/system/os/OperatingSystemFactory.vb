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

    Public Class OperatingSystemFactory
        Public f_logUtil As LogUtil
        Public f_genericOperatingSystem As GenericOperatingSystem
        Public Shared f_instance As OperatingSystemFactory

        Shared Sub New()
            OperatingSystemFactory.f_instance = New OperatingSystemFactory()
        End Sub

        Private Sub jfields_OperatingSystemFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_genericOperatingSystem = NoOperatingSystem.f_NO_OPERATING_SYSTEM
        End Sub
    

        Public Shared Overloads Function getInstance() As OperatingSystemFactory
        Return OperatingSystemFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_OperatingSystemFactory()
        End Sub
    

        Public Overridable Overloads Function getOperatingSystemInstance() As GenericOperatingSystem
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Try
            Dim osString As String = JR.toString(New StringMaker().append("OperatingSystem Info: ").append(JR.toString(Me.f_genericOperatingSystem)))
            JSystem.f_out.println(osString)
            Me.f_logUtil.putF(osString, Me, commonStrings_.f_GET_INSTANCE)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_GET_INSTANCE, e)
            Else
                Throw
            End If
        End Try
        Return Me.f_genericOperatingSystem
        End Function
    End Class

End Namespace

