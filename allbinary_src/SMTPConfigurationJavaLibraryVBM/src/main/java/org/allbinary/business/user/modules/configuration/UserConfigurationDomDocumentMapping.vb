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

    Public Class UserConfigurationDomDocumentMapping
        Implements DomDocumentMappingInterface
        Public f_userConfigurationInterface As UserConfigurationInterface
    

        Public Sub New(ByVal userConfigurationInterface_ As UserConfigurationInterface)
        Me.f_userConfigurationInterface = userConfigurationInterface_
        End Sub
    

        Public Overridable Overloads Function toXmlDoc() As Document
        Dim document_ As Document = DomDocumentHelper.create()
        Dim node_ As Node = New UserConfigurationView(Me.f_userConfigurationInterface).toXmlNode(document_)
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

