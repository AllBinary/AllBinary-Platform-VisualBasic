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

    Public Class OperatingSystems
        Public f_LINUX As String
        Public f_WINDOWS As String
        Public f_SOLARIS As String
        Public f_WINDOWS2000 As String
        Public f_WINDOWS_NT As String
        Public f_WINDOWS_10 As String
        Public f_WINDOWS_11 As String
        Public f_WINDOWS_VISTA As String
        Public f_WINDOWS_XP As String
        Public f_ANDROID As String
        Public f_HARMONY As String
        Public f_unknownSpecificOSAllowed As Boolean
        Public Shared f_instance As OperatingSystems

        Shared Sub New()
            OperatingSystems.f_instance = New OperatingSystems()
        End Sub

        Private Sub jfields_OperatingSystems()
            Me.f_LINUX = "Linux"
            Me.f_WINDOWS = "Windows"
            Me.f_SOLARIS = "Solaris"
            Me.f_WINDOWS2000 = "Windows 2000"
            Me.f_WINDOWS_NT = "Windows NT"
            Me.f_WINDOWS_10 = "Windows 10"
            Me.f_WINDOWS_11 = "Windows 11"
            Me.f_WINDOWS_VISTA = "Windows Vista"
            Me.f_WINDOWS_XP = "Windows XP"
            Me.f_ANDROID = Me.f_LINUX
            Me.f_HARMONY = "HarmonyOS"
            Me.f_unknownSpecificOSAllowed = True
        End Sub
    

        Public Sub New()
            Me.jfields_OperatingSystems()
        End Sub
    

        Public Overridable Overloads Function isUnknownSpecificOSAllowed() As Boolean
        Return Me.f_unknownSpecificOSAllowed
        End Function
    

        Public Overridable Overloads Sub setUnknownSpecificOSAllowed(ByVal aUnknownSpecificOSAllowed As Boolean)
        Me.f_unknownSpecificOSAllowed = aUnknownSpecificOSAllowed
        End Sub
    

        Public Shared Overloads Function getInstance() As OperatingSystems
        Return OperatingSystems.f_instance
        End Function
    End Class

End Namespace

