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

    Public Class EditThemeValidationView
        Inherits ThemeCustomizerView
        Implements ValidationComponentInterface
        Public f_logUtil As LogUtil

        Private Sub jfields_EditThemeValidationView()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface)
            MyBase.New(transformInfoInterface_)
            Me.jfields_EditThemeValidationView()
        
        End Sub
    

        Public Overridable Overloads Function isValid() As Object
        Try
            Dim isValid_ As Object = True
            Dim categoryFactoryInterface_ As CategoryFactoryInterface = New StoreThemeCategoryFactory(Me.getTransformInfoInterface())
            Dim categoryLoaderInterface_ As CategoryLoaderInterface = CategoryLoaderFactory.getInstance(categoryFactoryInterface_)
            Dim rootStoreThemeCategoryInterface As StoreThemeCategoryInterface = CType(categoryFactoryInterface_.getRootInstance(), StoreThemeCategoryInterface)
            Dim storeThemeCategoryInterface_ As StoreThemeCategoryInterface = CType(categoryLoaderInterface_.getAll(CType(rootStoreThemeCategoryInterface, CategoryInterface)), StoreThemeCategoryInterface)
            Me.f_validationInterface = New StoreThemeCategoryPathValidationView(CType(storeThemeCategoryInterface_, StoreThemeCategoryInterface))
            isValid_ = Me.f_validationInterface.isValid()
            Dim domNodeInterface_ As DomNodeInterface = CType(Me.f_validationInterface, DomNodeInterface)
            Dim document_ As Document = DomDocumentHelper.create()
            document_.appendChild(domNodeInterface_.toXmlNode(document_))
            Dim documentString As String = XmlDocumentHelper.toString(document_)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                Me.f_logUtil.putF("Setting Data: " & JR.str(documentString), Me, Me.f_commonStrings.f_CONSTRUCTOR)
            End If
            Me.getTransformInfoInterface().setData(documentString)
            Return isValid_
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                Me.f_logUtil.put("Failed to validate", Me, Me.f_commonStrings.f_IS_VALID, e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function validationInfo() As String
        Try
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append(Me.f_validationInterface.validationInfo())
            Return JR.toString(stringBuffer)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                Me.f_logUtil.put("Failed to generate validation error info", Me, "validationInfo()", e)
            End If
            Return "Error Getting Validation Info"
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function toValidationInfoDoc() As Document
        Return Nothing
        End Function
    

        Public Overridable Overloads Function toValidationInfoNode(ByVal document_ As Document) As Node
        Return Nothing
        End Function
    

        Public Overloads Overrides Function getTransformInfoInterface() As TransformInfoInterface
        Return MyBase.getTransformInfoInterface()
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

        Private Function jimpl_ValidationInterface_isValid_1() As Object Implements ValidationInterface.isValid
            Return Me.isValid()
        End Function

        Private Function jimpl_ValidationInterface_toValidationInfoNode_2(ByVal jp0 As Document) As Node Implements ValidationInterface.toValidationInfoNode
            Return Me.toValidationInfoNode(jp0)
        End Function

        Private Function jimpl_ValidationInterface_toValidationInfoDoc_3() As Document Implements ValidationInterface.toValidationInfoDoc
            Return Me.toValidationInfoDoc()
        End Function

        Private Function jimpl_ValidationInterface_validationInfo_4() As String Implements ValidationInterface.validationInfo
            Return Me.validationInfo()
        End Function

        Private Function jimpl_DomDocumentMappingInterface_toXmlDoc_1() As Document Implements DomDocumentMappingInterface.toXmlDoc
            Return Me.toXmlDoc()
        End Function

        Private Function jimpl_CompositeTransformInfoInterface_getTransformInfoInterface_1() As TransformInfoInterface Implements CompositeTransformInfoInterface.getTransformInfoInterface
            Return Me.getTransformInfoInterface()
        End Function
    End Class

End Namespace

