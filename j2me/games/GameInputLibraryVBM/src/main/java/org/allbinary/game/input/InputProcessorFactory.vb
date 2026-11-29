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

    Public Class InputProcessorFactory
        Public f_inputProcessor As InputProcessor
        Public Shared f_instance As InputProcessorFactory

        Shared Sub New()
            InputProcessorFactory.f_instance = New InputProcessorFactory()
        End Sub

        Public Sub New()
            Me.jfields_InputProcessorFactory()
        End Sub

        Private Sub jfields_InputProcessorFactory()
            Me.f_inputProcessor = New InputProcessor()
        End Sub
    

        Public Shared Overloads Function getInstance() As InputProcessorFactory
        Return InputProcessorFactory.f_instance
        End Function
    

        Public Overridable Overloads Function getInputProcessor() As InputProcessor
        Return Me.f_inputProcessor
        End Function
    End Class

End Namespace

