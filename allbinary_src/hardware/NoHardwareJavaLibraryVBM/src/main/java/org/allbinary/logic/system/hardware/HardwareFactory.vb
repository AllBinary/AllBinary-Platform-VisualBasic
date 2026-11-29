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
        Public f_SINGLETON As HardwareInterface
        Public Shared f_instance As HardwareFactory

        Shared Sub New()
            HardwareFactory.f_instance = New HardwareFactory()
        End Sub

        Private Sub jfields_HardwareFactory()
            Me.f_SINGLETON = NoHardware.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As HardwareFactory
        Return HardwareFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_HardwareFactory()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal os As OperatingSystemInterface) As HardwareInterface
        Try
            Return Me.f_SINGLETON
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

