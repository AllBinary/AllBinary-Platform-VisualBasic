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

    Public Class BasicProfileActionScriptProcessorNode
    

        Public Sub New(ByVal node_ As Node)
        Dim actionNode As Node = DomSearchHelper.getNode(GenericProfileActionScriptProcessorData.f_NAME, node_.getChildNodes())
        End Sub
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Dim node_ As Node = document_.createElement(GenericProfileActionScriptProcessorData.f_NAME)
        Return node_
        End Function
    End Class

End Namespace

