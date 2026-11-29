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

    Public Class SystemProperties
        Public f_OS_NAME As String
        Public f_OS_ARCH As String
        Public f_OS_VERSION As String
        Public f_USER_HOME As String
        Public Shared f_instance As SystemProperties

        Shared Sub New()
            SystemProperties.f_instance = New SystemProperties()
        End Sub

        Private Sub jfields_SystemProperties()
            Me.f_OS_NAME = "os.name"
            Me.f_OS_ARCH = "os.arch"
            Me.f_OS_VERSION = "os.version"
            Me.f_USER_HOME = "user.home"
        End Sub
    

        Public Shared Overloads Function getInstance() As SystemProperties
        Return SystemProperties.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_SystemProperties()
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return JSystem.getProperty(Me.f_OS_NAME)
        End Function
    

        Public Overridable Overloads Function getArch() As String
        Return JSystem.getProperty(Me.f_OS_ARCH)
        End Function
    

        Public Overridable Overloads Function getVersion() As String
        Return JSystem.getProperty(Me.f_OS_VERSION)
        End Function
    

        Public Overridable Overloads Function getUserHomePath() As String
        Return JSystem.getProperty(Me.f_USER_HOME)
        End Function
    End Class

End Namespace

