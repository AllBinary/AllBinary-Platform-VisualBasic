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

    Public Class CategoryComponent
        Inherits CategoryView
        Implements TransformInterface
        Public f_NO_TYPE As Integer

        Private Sub jfields_CategoryComponent()
            Me.f_NO_TYPE = 0
        End Sub
    

        Public Sub New(ByVal categoryInterface_ As CategoryInterface)
            MyBase.New(categoryInterface_)
            Me.jfields_CategoryComponent()
        
        End Sub
    

        Public Overridable Overloads Function getTypeId() As Integer
        Return Me.f_NO_TYPE
        End Function
    

        Public Overridable Overloads Function getTransformDocumentInterface() As TransformDocumentInterface
        Return Nothing
        End Function
    

        Public Overridable Overloads Function getTransformInfoInterface() As TransformInfoInterface
        Return Nothing
        End Function
    

        Public Overridable Overloads Sub setTransformDocumentInterface(ByVal viewDocumentInterface As TransformDocumentInterface)
        End Sub
    

        Public Overridable Overloads Function toXmlDoc() As Document
        Dim document_ As Document = DomDocumentHelper.create()
        document_.appendChild(New CategoryView(Me.getCategoryInterface()).toXmlNode(document_))
        Return document_
        End Function
    

        Public Overridable Overloads Function view() As String
        Return Nothing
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

