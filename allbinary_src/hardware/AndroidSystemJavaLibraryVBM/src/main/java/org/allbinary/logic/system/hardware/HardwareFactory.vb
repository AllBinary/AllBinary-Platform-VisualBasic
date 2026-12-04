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

    Public Class HardwareFactory
        Public f_logUtil As LogUtil
        Public f_tsUtil As TsUtil
        Public Shared f_instance As HardwareFactory

        Shared Sub New()
            HardwareFactory.f_instance = New HardwareFactory()
        End Sub

        Private Sub jfields_HardwareFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_tsUtil = TsUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As HardwareFactory
        Return HardwareFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_HardwareFactory()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal os As GenericOperatingSystem) As HardwareInterface
        Try
            Dim operatingSystems_ As OperatingSystems = OperatingSystems.getInstance()
            If Me.f_tsUtil.compareTo(os.getName(), operatingSystems_.f_ANDROID) = 0 Then
                Return New AndroidHardware()
            ElseIf Me.f_tsUtil.compareTo(os.getName(), operatingSystems_.f_HARMONY) = 0 Then
                Return New AndroidHardware()
            End If
            Throw JR.toThrow(New JException("No Hardware Imp for: " & JR.str(os.getName())))
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put("Ignoring Exception Returning NoHardware", Me, commonStrings_.f_GET_INSTANCE, e)
            Return New NoHardware()
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

