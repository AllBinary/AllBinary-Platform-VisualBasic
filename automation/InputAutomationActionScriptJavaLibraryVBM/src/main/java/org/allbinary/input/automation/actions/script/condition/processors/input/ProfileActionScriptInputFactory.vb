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

    Public Class ProfileActionScriptInputFactory
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal node_ As Node) As ProfileActionScriptInputInterface
        Dim profileActionScriptInputInterface_ As ProfileActionScriptInputInterface = Nothing
        If DomSearchHelper.getNodeNoThrow(KeyboardActionScriptInputData.f_NAME, node_.getChildNodes()) IsNot Nothing Then
            profileActionScriptInputInterface_ = New KeyboardActionScriptInput(node_)
        ElseIf DomSearchHelper.getNodeNoThrow(MouseActionScriptInputData.f_NAME, node_.getChildNodes()) IsNot Nothing Then
            profileActionScriptInputInterface_ = New MouseActionScriptInput(node_)
        Else
            Throw JR.toThrow(New JException("No Such ActionScript Input"))
        End If
        Return profileActionScriptInputInterface_
        End Function
    End Class

End Namespace

