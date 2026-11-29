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

    Public Class InitInfo2
        Public f_directory As Directory
        Public Shared f_instance As InitInfo2

        Shared Sub New()
            InitInfo2.f_instance = New InitInfo2()
        End Sub

        Public Sub New()
            Me.jfields_InitInfo2()
        End Sub

        Private Sub jfields_InitInfo2()
            Me.f_directory = Directory.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As InitInfo2
        Return InitInfo2.f_instance
        End Function
    

        Public Overridable Overloads Function isTestHtmlPathValid(ByVal value As AbPath) As Boolean
        Return Me.f_directory.create(value)
        End Function
    

        Public Overridable Overloads Function isMainPathValid(ByVal value As AbPath) As Boolean
        Return Me.f_directory.create(value)
        End Function
    End Class

End Namespace

