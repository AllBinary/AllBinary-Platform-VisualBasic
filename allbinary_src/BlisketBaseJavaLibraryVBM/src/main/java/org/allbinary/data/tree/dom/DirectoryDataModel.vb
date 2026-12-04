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

    Public Class DirectoryDataModel
        Implements DomNodeInterface, TransformInterface
        Public f_fileBasicArrayList As BasicArrayList
        Public f_transformDocumentInterface As TransformDocumentInterface
        Public f_NO_TYPE As Integer

        Private Sub jfields_DirectoryDataModel()
            Me.f_NO_TYPE = 0
        End Sub
    

        Public Sub New(ByVal file_ As AbFile)
            Me.jfields_DirectoryDataModel()
        Me.f_fileBasicArrayList = Directory.getInstance().search(file_)
        Me.f_transformDocumentInterface = CType(TransformDocumentFactory.getInstance(), TransformDocumentInterface)
        End Sub
    

        Public Overridable Overloads Function getTypeId() As Integer
        Return Me.f_NO_TYPE
        End Function
    

        Public Overridable Overloads Function getTransformInfoInterface() As TransformInfoInterface
        Return Nothing
        End Function
    

        Public Overridable Overloads Sub setTransformDocumentInterface(ByVal transformDocumentInterface_ As TransformDocumentInterface)
        Me.f_transformDocumentInterface = transformDocumentInterface_
        End Sub
    

        Public Overridable Overloads Function getTransformDocumentInterface() As TransformDocumentInterface
        Return Me.f_transformDocumentInterface
        End Function
    

        Public Overridable Overloads Function toXmlNode(ByVal document_ As Document) As Node
        Dim dirNode As Node = document_.createElement("dir")
        Dim size As Integer = Me.f_fileBasicArrayList.size()
        Dim nextFile As AbFile = Nothing
        Dim fileNode As Node = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            nextFile = CType(Me.f_fileBasicArrayList.[get](index), AbFile)
            fileNode = New FileDomDataModel(nextFile).toXmlNode(document_)
            dirNode.appendChild(fileNode)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return dirNode
        End Function
    

        Public Overridable Overloads Function toXmlDoc() As Document
        Return Me.getTransformDocumentInterface().getDoc()
        End Function
    

        Public Overridable Overloads Function view() As String
        Dim node_ As Node = Me.toXmlNode(Me.getTransformDocumentInterface().getDoc())
        Me.getTransformDocumentInterface().getBaseNode().appendChild(node_)
        Return XmlDocumentHelper.toString(Me.getTransformDocumentInterface().getDoc())
        End Function

        Private Function jimpl_DomNodeInterface_toXmlNode_1(ByVal jp0 As Document) As Node Implements DomNodeInterface.toXmlNode
            Return Me.toXmlNode(jp0)
        End Function

        Private Function jimpl_TransformInterface_getTypeId_1() As Integer Implements TransformInterface.getTypeId
            Return Me.getTypeId()
        End Function

        Private Sub jimpl_TransformInterface_setTransformDocumentInterface_2(ByVal jp0 As TransformDocumentInterface) Implements TransformInterface.setTransformDocumentInterface
            Me.setTransformDocumentInterface(jp0)
        End Sub

        Private Function jimpl_TransformInterface_getTransformDocumentInterface_3() As TransformDocumentInterface Implements TransformInterface.getTransformDocumentInterface
            Return Me.getTransformDocumentInterface()
        End Function

        Private Function jimpl_TransformInterface_view_4() As String Implements TransformInterface.view
            Return Me.view()
        End Function

        Private Function jimpl_DomDocumentMappingInterface_toXmlDoc_1() As Document Implements DomDocumentMappingInterface.toXmlDoc
            Return Me.toXmlDoc()
        End Function

        Private Function jimpl_CompositeTransformInfoInterface_getTransformInfoInterface_1() As TransformInfoInterface Implements CompositeTransformInfoInterface.getTransformInfoInterface
            Return Me.getTransformInfoInterface()
        End Function
    End Class

End Namespace

