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

    Public Class MidletStrings
        Public f_COMMAND_ACTION As String
        Public Shared f_instance As MidletStrings

        Shared Sub New()
            MidletStrings.f_instance = New MidletStrings()
        End Sub

        Public Sub New()
            Me.jfields_MidletStrings()
        End Sub

        Private Sub jfields_MidletStrings()
            Me.f_COMMAND_ACTION = "commandAction"
        End Sub
    

        Public Shared Overloads Function getInstance() As MidletStrings
        Return MidletStrings.f_instance
        End Function
    End Class

End Namespace

