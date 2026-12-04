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

    Public Class SystemHardwareFactory
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_hardwareInterface As HardwareInterface
        Public Shared f_instance As SystemHardwareFactory

        Shared Sub New()
            SystemHardwareFactory.f_instance = New SystemHardwareFactory()
        End Sub

        Private Sub jfields_SystemHardwareFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_hardwareInterface = NoHardware.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As SystemHardwareFactory
        Return SystemHardwareFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_SystemHardwareFactory()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal operatingSystemInterface_ As GenericOperatingSystem) As HardwareInterface
        Try
            If JR.same(Me.f_hardwareInterface, NoHardware.getInstance()) Then
                Me.f_hardwareInterface = HardwareFactory.getInstance().getInstance(operatingSystemInterface_)
            End If
            Me.f_logUtil.putF("Found Hardware", Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_CONSTRUCTOR, e)
            Else
                Throw
            End If
        End Try
        Return Me.f_hardwareInterface
        End Function
    

        Public Shared Overloads Function static_toString() As String
        Dim systemHardwareFactory_ As SystemHardwareFactory = SystemHardwareFactory.getInstance()
        Dim osBuffer As StringMaker = New StringMaker()
        osBuffer.append(("Hardware Info: " & ChrW(10) & ""))
        If systemHardwareFactory_.f_hardwareInterface IsNot Nothing Then
            osBuffer.append(JR.toString(systemHardwareFactory_.f_hardwareInterface))
        Else
            osBuffer.append(StringUtil.getInstance().f_NULL_STRING)
        End If
        Return JR.toString(osBuffer)
        End Function
    End Class

End Namespace

