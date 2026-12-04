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

    Public Class ContextConfigurationDomDocumentMapping
        Implements DomDocumentMappingInterface
        Public f_contextConfigurationInterface As ContextConfigurationInterface
    

        Public Sub New(ByVal contextConfigurationInterface_ As ContextConfigurationInterface)
        Me.f_contextConfigurationInterface = contextConfigurationInterface_
        End Sub
    

        Public Overridable Overloads Function toXmlDoc() As Document
        Dim document_ As Document = DomDocumentHelper.create()
        Dim node_ As Node = New ContextConfigurationView(Me.f_contextConfigurationInterface).toXmlNode(document_)
        document_.appendChild(node_)
        Return document_
        End Function
    

        Public Overridable Overloads Function toDomDocumentString() As String
        Return XmlDocumentHelper.toString(Me.toXmlDoc())
        End Function

        Private Function jimpl_DomDocumentMappingInterface_toXmlDoc_1() As Document Implements DomDocumentMappingInterface.toXmlDoc
            Return Me.toXmlDoc()
        End Function
    End Class

End Namespace

