' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2022 AllBinary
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

    Public Class AboutCommandProcessor
        Public Shared f_instance As AboutCommandProcessor

        Shared Sub New()
            AboutCommandProcessor.f_instance = New AboutCommandProcessor()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As AboutCommandProcessor
        Return AboutCommandProcessor.f_instance
        End Function
    

        Public Overridable Overloads Sub process(ByVal midletCommandListener As CommandListener, ByVal command_ As Command, ByVal canvas_ As Canvas)
        midletCommandListener.commandAction(command_, canvas_)
        End Sub
    End Class

End Namespace

