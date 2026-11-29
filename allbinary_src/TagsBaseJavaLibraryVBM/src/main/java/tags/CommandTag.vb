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

    Public Class CommandTag
        Inherits CustomTagSupport
        Public f_tagStrings As TagStrings
        Public f_command As String

        Private Sub jfields_CommandTag()
            Me.f_tagStrings = TagStrings.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_CommandTag()
        End Sub
    

        Public Overridable Overloads Sub setCommand(ByVal command As String)
        Me.f_command = command
        End Sub
    

        Public Overridable Overloads Function getCommand() As String
        Return Me.f_command
        End Function
    End Class

End Namespace

