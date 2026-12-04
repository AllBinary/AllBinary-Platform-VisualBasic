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
        Public Shared f_instance As HardwareFactory

        Shared Sub New()
            HardwareFactory.f_instance = New HardwareFactory()
        End Sub
    

        Public Shared Overloads Function getInstance() As HardwareFactory
        Return HardwareFactory.f_instance
        End Function
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal os As GenericOperatingSystem) As HardwareInterface
        Try
            Dim operatingSystems_ As OperatingSystems = OperatingSystems.getInstance()
            If JString.compareTo(os.getName(), operatingSystems_.f_LINUX) = 0 Then
                Return CType(New LinuxHardware(), HardwareInterface)
            ElseIf JString.indexOf(os.getName(), operatingSystems_.f_WINDOWS) >= 0 Then
                Return CType(New WindowsHardware(), HardwareInterface)
            End If
            Throw JR.toThrow(New JException("No Hardware Imp for: " & JR.str(os.getName())))
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

