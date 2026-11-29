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

    Public Class ProfileActionScriptOutputFactory
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal node As Node) As ProfileActionScriptOutputInterface
        Dim profileActionScriptOutputInterface As ProfileActionScriptOutputInterface = Nothing
        If DomSearchHelper.getNodeNoThrow(ImageActionScriptOutputData.f_NAME, node.getChildNodes()) IsNot Nothing Then
            profileActionScriptOutputInterface = New ImageActionScriptOutput(node)
        Else
            Throw JR.toThrow(New JException("No Such ActionScript Output"))
        End If
        Return profileActionScriptOutputInterface
        End Function
    End Class

End Namespace

