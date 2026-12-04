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

    Public Class TransformInfoDomNodeView
        Inherits TransformInfoDomNode
        Implements DomNodeInterface
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface, ByVal mapping As String)
            MyBase.New(transformInfoInterface_, mapping)
        
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface)
            MyBase.New(transformInfoInterface_)
        
        End Sub
    

        Public Sub New(ByVal name As String, ByVal mappedName As String)
            MyBase.New(name, mappedName)
        
        End Sub
    

        Public Sub New(ByVal name As String)
            MyBase.New(name, Nothing)
        
        End Sub
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Dim transformInfoData_ As TransformInfoData = TransformInfoData.getInstance()
        Dim subViewNode As Node = document_.createElement(transformInfoData_.f_NAME)
        Dim viewNameAttr As Attr = document_.createAttribute(transformInfoData_.f_NAME)
        viewNameAttr.setValue(Me.getTransformInfoInterface().getName())
        Dim componentNodeAttributes As NamedNodeMap = subViewNode.getAttributes()
        componentNodeAttributes.setNamedItem(viewNameAttr)
        If Me.getMappedName() IsNot Nothing Then
            Dim mappedNameAttr As Attr = document_.createAttribute(transformInfoData_.f_MAPPED)
            mappedNameAttr.setValue(Me.getMappedName())
            componentNodeAttributes.setNamedItem(mappedNameAttr)
        End If
        Return subViewNode
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function
    End Class

End Namespace

