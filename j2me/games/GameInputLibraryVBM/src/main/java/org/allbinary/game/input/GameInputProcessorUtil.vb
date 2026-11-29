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

    Public Class GameInputProcessorUtil

        Public Sub New()
        End Sub
    

        Public Shared Overloads Sub init(ByVal inputProcessorArray As GameInputProcessor())
        Dim noInputProcessor As GameInputProcessor = GameInputProcessor.getInstance()
        Dim total As Integer = InputFactory.getInstance().f_MAX
        If True Then
        Dim index As Integer = 0
        Do While index < total
            Dim inputProcessorCanBeNull As GameInputProcessor = inputProcessorArray(index)
            If inputProcessorCanBeNull Is Nothing Then
                inputProcessorArray(index) = noInputProcessor
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    End Class

End Namespace

