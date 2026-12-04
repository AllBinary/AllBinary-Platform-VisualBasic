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

    Public Class CommandTextItem
        Inherits ABTextItem
        Public f_command As Command
    

        Public Sub New(ByVal command_ As Command, ByVal layout_ As Integer, ByVal altText As String, ByVal backgroundBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor)
            MyBase.New(command_.getLabel(), layout_, altText, backgroundBasicColor, foregroundBasicColor)
        
        Me.f_command = command_
        End Sub
    

        Public Overloads Overrides Function isFocusable() As Boolean
        Return True
        End Function
    

        Public Overridable Overloads Function getCommand() As Command
        Return Me.f_command
        End Function
    End Class

End Namespace

