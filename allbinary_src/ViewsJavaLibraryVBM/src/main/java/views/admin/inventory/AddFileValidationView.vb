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

    Public Class AddFileValidationView
        Inherits InventoryItemView
        Implements ValidationComponentInterface
        Public f_logUtil As LogUtil
        Public f_basicItemData As BasicItemData
        Public Const f_ADDPRODUCT As String = "Add Product"
        Public Shared f_NEXTSTEP As String

        Shared Sub New()
            AddFileValidationView.f_NEXTSTEP = JR.str(CommonLabels.getInstance().f_NEXT) & " Step"
        End Sub

        Private Sub jfields_AddFileValidationView()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_basicItemData = BasicItemData.getInstance()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface)
            MyBase.New(transformInfoInterface_)
            Me.jfields_AddFileValidationView()
        
        End Sub
    

        Public Overridable Overloads Function isValid() As Object
        Try
            Dim command As String = CType(Me.getRequestHashMap().[get](GLOBALS2.f_ADMINCOMMAND), String)
            If StringValidationUtil.getInstance().isEmpty(command) OrElse ((JString.compareTo(command, AddFileValidationView.f_ADDPRODUCT) <> 0) AndAlso (JString.compareTo(command, AddFileValidationView.f_NEXTSTEP) <> 0)) Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                    Dim stringBuffer As StringMaker = New StringMaker()
                    stringBuffer.append("Invalid AdminCommand: ")
                    stringBuffer.append(command)
                    stringBuffer.append(" must be: ")
                    stringBuffer.append(AddFileValidationView.f_ADDPRODUCT)
                    stringBuffer.append(" or ")
                    stringBuffer.append(AddFileValidationView.f_NEXTSTEP)
                    Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_commonStrings.f_IS_VALID)
                End If
                Return False
            End If
            Dim basicItemValidation_ As BasicItemValidation = New BasicItemValidation(Me.f_itemInterface)
            If JR.same(basicItemValidation_.isValid(), False) Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                    Me.f_logUtil.putF(basicItemValidation_.validationInfo(), Me, Me.f_commonStrings.f_IS_VALID)
                End If
                Return False
            End If
            Dim storeFrontInterface_ As StoreFrontInterface = StoreFrontFactory.getInstance(Me.getWeblisketSession().getStoreName())
            Me.f_itemInterface.setCategory(JR.str(storeFrontInterface_.getCategoryPath()) & JR.str(Me.f_itemInterface.getCategory()))
            Dim fullCategory As String = JR.toString(New StringMaker().append(URLGLOBALS.getWebappPath()).append(storeFrontInterface_.getCurrentHostNamePath()).append(Me.f_itemInterface.getCategory()))
            Dim categoryFile As AbFile = AbFile.createAbFile(fullCategory)
            If Not (categoryFile.isDirectory()) Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                    Me.f_logUtil.putF("Category Does Not Exist: " & JR.str(fullCategory), Me, Me.f_commonStrings.f_IS_VALID)
                End If
                Return False
            End If
            If InventoryEntityFactory.getInstance().getInventoryEntityInstance().getItem(Me.f_itemInterface.getId()) IsNot Nothing Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                    Me.f_logUtil.putF("Item Already Exists", Me, Me.f_commonStrings.f_IS_VALID)
                End If
                Return False
            End If
            Dim imageFileItemObject As Object = Me.getRequestHashMap().[get](Me.f_basicItemData.f_IMAGE)
            If HttpFileUploadUtil.getInstance().isValid(imageFileItemObject) Then
                Dim fileItem As FileItem = CType(imageFileItemObject, FileItem)
                Dim fileName As String = fileItem.getName()
                Dim size As Long = fileItem.getSize()
                HttpFileUploadUtil.log(fileItem)
                If JR.same(Me.isValid(fileName, size), False) Then
                    Return False
                End If
            End If
            Return True
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                Me.f_logUtil.put("Exception in validation", Me, Me.f_commonStrings.f_IS_VALID, e)
            End If
            Return False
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
    

        Public Overridable Overloads Function validationInfo() As String
        Try
            Dim stringBuffer As StringMaker = New StringMaker()
            Dim command As String = CType(Me.getRequestHashMap().[get](GLOBALS2.f_ADMINCOMMAND), String)
            If StringValidationUtil.getInstance().isEmpty(command) OrElse ((JString.compareTo(command, AddFileValidationView.f_ADDPRODUCT) <> 0) AndAlso (JString.compareTo(command, AddFileValidationView.f_NEXTSTEP) <> 0)) Then
                Return StringUtil.getInstance().f_EMPTY_STRING
            End If
            Dim basicItemValidation_ As BasicItemValidation = New BasicItemValidation(Me.f_itemInterface)
            If JR.same(basicItemValidation_.isValid(), False) Then
                stringBuffer.append(basicItemValidation_.validationInfo())
                stringBuffer.append("<br/>")
            End If
            Dim storeFrontInterface_ As StoreFrontInterface = StoreFrontFactory.getInstance(Me.getWeblisketSession().getStoreName())
            Dim fullCategory As String = JR.toString(New StringMaker().append(URLGLOBALS.getWebappPath()).append(storeFrontInterface_.getCurrentHostNamePath()).append(Me.f_itemInterface.getCategory()))
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("Category: " & JR.str(fullCategory), Me, "validationInfo()")
            End If
            Dim categoryFile As AbFile = AbFile.createAbFile(fullCategory)
            If Not (categoryFile.isDirectory()) Then
                stringBuffer.append("Category ")
                stringBuffer.append(Me.f_itemInterface.getCategory())
                stringBuffer.append(" does not exist.<br />")
            End If
            Try
                If InventoryEntityFactory.getInstance().getInventoryEntityInstance().getItem(Me.f_itemInterface.getId()) IsNot Nothing Then
                    stringBuffer.append("Id is already in use. Refresh the page for a valid id.<br/>")
                End If
            Catch jex3 As System.Exception
                Dim jt3 As Object = JR.throwable(jex3)
                If TypeOf jt3 Is MoneyException Then
                    Dim e As MoneyException = jt3
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                    Me.f_logUtil.putF("Existing Item With MoneyException", Me, "validationInfo()")
                End If
                Else
                    Throw
                End If
            End Try
            Dim anyType As Object = Me.getRequestHashMap().[get](Me.f_basicItemData.f_IMAGE)
            If HttpFileUploadUtil.getInstance().isValid(anyType) Then
                Dim fileItem As FileItem = CType(anyType, FileItem)
                Dim fileName As String = fileItem.getName()
                Dim fileItemFieldName As String = fileItem.getFieldName()
                Dim size As Long = fileItem.getSize()
                Me.validationInfo(stringBuffer, fileName, fileItemFieldName, size)
            End If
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
    

        Public Overloads Function isValid(ByVal fileName As String, ByVal size As Long) As Object
        Dim fileData_ As FileData = FileData.getInstance()
        If size > fileData_.f_MINIMAGEFILESIZE Then
            If size < fileData_.f_MAXIMAGEFILESIZE Then
                If Not (StringValidationUtil.getInstance().isValidRequired(fileName, fileData_.f_MINLEN, fileData_.f_MAXLEN)) Then
                    Return False
                Else
                    Dim pathData As AbPathData = AbPathData.getInstance()
                    Dim extension As String = pathData.getExtension(fileName)
                    Dim uploadMedia As UploadMediaSingleton = UploadMediaSingleton.getInstance()
                    If (Not (uploadMedia.isWriterSupported(extension))) AndAlso (Not (uploadMedia.isReaderSupported(extension))) Then
                        Return False
                    End If
                End If
            Else
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                    Dim stringBuffer As StringMaker = New StringMaker()
                    stringBuffer.append("File Size To Large: ")
                    stringBuffer.appendlong(size)
                    stringBuffer.append(">")
                    stringBuffer.appendint(fileData_.f_MAXIMAGEFILESIZE)
                    Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_commonStrings.f_IS_VALID)
                End If
                Return False
            End If
            Me.processImageFiles()
        Else
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append("File Size To Small: ")
                stringBuffer.appendlong(size)
                stringBuffer.append(">")
                stringBuffer.appendint(fileData_.f_MINIMAGEFILESIZE)
                Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_commonStrings.f_IS_VALID)
            End If
            Return False
        End If
        Return True
        End Function
    

        Public Overloads Sub validationInfo(ByVal stringBuffer As StringMaker, ByVal fileName As String, ByVal fileItemFieldName As String, ByVal size As Long)
        Dim fileData_ As FileData = FileData.getInstance()
        If size > fileData_.f_MINIMAGEFILESIZE Then
            If JString.compareTo(fileItemFieldName, Me.f_basicItemData.f_IMAGE) = 0 Then
                If size < fileData_.f_MAXIMAGEFILESIZE Then
                    If Not (StringValidationUtil.getInstance().isValidRequired(fileName, fileData_.f_MINLEN, fileData_.f_MAXLEN)) Then
                        stringBuffer.append("FileName must be >")
                        stringBuffer.appendint(fileData_.f_MINLEN)
                        stringBuffer.append(" and <")
                        stringBuffer.appendint(fileData_.f_MAXLEN)
                        stringBuffer.append("<br/>")
                    Else
                        Dim pathData As AbPathData = AbPathData.getInstance()
                        Dim extension As String = pathData.getExtension(fileName)
                        Dim uploadMedia As UploadMediaSingleton = UploadMediaSingleton.getInstance()
                        If (Not (uploadMedia.isWriterSupported(extension))) AndAlso (Not (uploadMedia.isReaderSupported(extension))) Then
                            stringBuffer.append("Image type: ")
                            stringBuffer.append(extension)
                            stringBuffer.append(" not supported.<br />")
                        End If
                    End If
                Else
                    stringBuffer.append("Image File Is To Large. ")
                    stringBuffer.appendint(fileData_.f_MINIMAGEFILESIZE)
                    stringBuffer.append(" < > ")
                    stringBuffer.appendint(fileData_.f_MAXIMAGEFILESIZE)
                    stringBuffer.append("<br/>")
                End If
            End If
        Else
            stringBuffer.append("Image File Is To Small. ")
            stringBuffer.appendint(fileData_.f_MINIMAGEFILESIZE)
            stringBuffer.append(" < > ")
            stringBuffer.appendint(fileData_.f_MAXIMAGEFILESIZE)
            stringBuffer.append("<br/>")
        End If
        End Sub
    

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

