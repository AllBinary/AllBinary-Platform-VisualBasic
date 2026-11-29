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

    Public Class DesktopBundle
        Public f_bundle As Bundle
        Public Const f_DESKTOP_SYMBOLIC_NAME As String = "org.knopflerfish.bundle.desktop"
    

        Public Sub New()
        Dim bundleContext As BundleContext = InputAutomationBundleActivator.getBundleContext()
        If bundleContext IsNot Nothing Then
            Dim bundleArray As Bundle() = bundleContext.getBundles()
            If True Then
            Dim index As Integer = 0
            Do While index < bundleArray.Length
                Dim bundle As Bundle = bundleArray(index)
                Dim symbolicName As String = bundle.getSymbolicName()
                If JString.compareTo(symbolicName, DesktopBundle.f_DESKTOP_SYMBOLIC_NAME) = 0 Then
                    Me.f_bundle = bundle
                End If
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
        Else
            Dim textJDialog As JDialog = New BasicTextJDialog("BundlContext is Null")
            textJDialog.setVisible(True)
        End If
        End Sub
    

        Public Overridable Overloads Sub start()
        Me.f_bundle.start()
        End Sub
    End Class

End Namespace

