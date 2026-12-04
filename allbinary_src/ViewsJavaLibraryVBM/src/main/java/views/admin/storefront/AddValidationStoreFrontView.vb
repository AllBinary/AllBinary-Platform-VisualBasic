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

    Public Class AddValidationStoreFrontView
        Inherits HttpContextView
        Implements ValidationComponentInterface
        Public f_logUtil As LogUtil
        Public f_newStoreFrontInterface As StoreFrontInterface

        Private Sub jfields_AddValidationStoreFrontView()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface)
            MyBase.New(transformInfoInterface_)
            Me.jfields_AddValidationStoreFrontView()
        
        Me.f_newStoreFrontInterface = CType(New StoreFront(CType(Me.getPageContext().getRequest(), HttpServletRequest)), StoreFrontInterface)
        If Me.f_newStoreFrontInterface.getName() Is Nothing Then
        Me.f_newStoreFrontInterface.setName(Me.getWeblisketSession().getStoreName())
        End If
        End Sub
    

        Public Overridable Overloads Function isValid() As Object
        Try
            Dim valid As Object = True
            If JR.same(Me.f_newStoreFrontInterface.isValid(), False) Then
                valid = False
            End If
            If StoreFrontFactory.getInstance(Me.f_newStoreFrontInterface.getName()) IsNot Nothing Then
                valid = False
            End If
            If AbFile.createAbFileFromAbPath(New AbPath(Me.getStoreViewsPath(), StringUtil.getInstance().f_EMPTY_STRING)).isFile() Then
                valid = False
            End If
            Return valid
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                Me.f_logUtil.put("Failed to validate form", Me, Me.f_commonStrings.f_IS_VALID, e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function getStoreViewsPath() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(URLGLOBALS.getMainPath())
        stringBuffer.append(FREEBLISKET_PATH_GLOBALS.getInstance().f_XSLPATH)
        stringBuffer.append(Me.f_newStoreFrontInterface.getName())
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function validationInfo() As String
        Try
            Dim stringBuffer As StringMaker = New StringMaker()
            If JR.same(Me.f_newStoreFrontInterface.isValid(), False) Then
                stringBuffer.append(Me.f_newStoreFrontInterface.validationInfo())
            End If
            If StoreFrontFactory.getInstance(Me.f_newStoreFrontInterface.getName()) IsNot Nothing Then
                stringBuffer.append("Store name already used<br/>")
            End If
            If AbFile.createAbFileFromAbPath(New AbPath(Me.getStoreViewsPath(), StringUtil.getInstance().f_EMPTY_STRING)).isFile() Then
                stringBuffer.append("Store name clashes with template name<br/>")
            End If
            Return JR.toString(stringBuffer)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                Me.f_logUtil.put("Failed to generate validation error info", Me, "validationInfo()", e)
            End If
            Return "Error Validating Form"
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
    

        Public Overloads Overrides Function view() As String
        Return ValidationOnlyTempUtil.getInstance().view(Me)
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

