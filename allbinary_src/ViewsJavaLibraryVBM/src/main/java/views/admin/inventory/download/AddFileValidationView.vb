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
        Inherits DownloadableInventoryItemView
        Implements ValidationComponentInterface
        Public f_logUtil As LogUtil
        Public f_basicItemData As BasicItemData
        Public Const f_ADDPRODUCT As String = "Finish"
        Public Const f_ADDANOTHERDOWNLOADABLE As String = "Add Another"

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
            If StringValidationUtil.getInstance().isEmpty(command) OrElse ((JString.compareTo(command, AddFileValidationView.f_ADDPRODUCT) <> 0) AndAlso (JString.compareTo(command, AddFileValidationView.f_ADDANOTHERDOWNLOADABLE) <> 0)) Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                    Me.f_logUtil.putF("Invalid AdminCommand=" & JR.str(command), Me, Me.f_commonStrings.f_IS_VALID)
                End If
                Return False
            End If
            Try
                Dim inventoryEntity_ As InventoryEntity = InventoryEntityFactory.getInstance().getInventoryEntityInstance()
                Me.f_itemInterface = inventoryEntity_.getItem(Me.f_id)
            Catch jex2 As System.Exception
                Dim jt2 As Object = JR.throwable(jex2)
                If TypeOf jt2 Is MoneyException Then
                    Dim e As MoneyException = jt2
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                    Me.f_logUtil.put("Existing Item With MoneyException", Me, Me.f_commonStrings.f_IS_VALID, e)
                End If
                Else
                    Throw
                End If
            End Try
            If Me.f_itemInterface Is Nothing Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                    Me.f_logUtil.putF("Item Does Not Exist", Me, Me.f_commonStrings.f_IS_VALID)
                End If
                Return False
            End If
            If JR.same(New BasicItemValidation(Me.f_itemInterface).isValid(), False) Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                    Me.f_logUtil.putF("BasicItem is not valid", Me, Me.f_commonStrings.f_IS_VALID)
                End If
                Return False
            End If
            Dim storeFrontInterface_ As StoreFrontInterface = StoreFrontFactory.getInstance(Me.getWeblisketSession().getStoreName())
            Dim fullCategory As String = JR.toString(New StringMaker().append(URLGLOBALS.getWebappPath()).append(storeFrontInterface_.getCurrentHostNamePath()).append(Me.f_itemInterface.getCategory()))
            Dim categoryFile As AbFile = AbFile.createAbFile(fullCategory)
            If Not (categoryFile.isDirectory()) Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                    Me.f_logUtil.putF("Category Does Not Exist: " & JR.str(fullCategory), Me, Me.f_commonStrings.f_IS_VALID)
                End If
                Return False
            End If
            Dim downloadableFileObject As Object = Me.getRequestHashMap().[get](DownloadItemData.f_FILE)
            If HttpFileUploadUtil.getInstance().isValid(downloadableFileObject) Then
                Dim fileItem As FileItem = CType(downloadableFileObject, FileItem)
                Dim fileName As String = fileItem.getName()
                Dim size_ As Long = fileItem.getSize()
                HttpFileUploadUtil.log(fileItem)
                If JR.same(Me.isValid(fileName, size_), False) Then
                    Return False
                Else
                    Me.processFile(fileItem)
                    Me.getRequestHashMap().put(DownloadItemData.f_SIZE, JLong.toString(size_))
                End If
            Else
                Me.getRequestHashMap().remove(DownloadItemData.f_FILE)
            End If
            Dim licenseFileObject As Object = Me.getRequestHashMap().[get](DownloadItemData.f_LICENSE_FILE)
            If HttpFileUploadUtil.getInstance().isValid(licenseFileObject) Then
                Dim fileItem As FileItem = CType(licenseFileObject, FileItem)
                Dim fileName As String = fileItem.getName()
                Dim size_ As Long = fileItem.getSize()
                HttpFileUploadUtil.log(fileItem)
                If JR.same(Me.isValid(fileName, size_), False) Then
                Else
                    Me.processFile(fileItem)
                End If
            Else
                Me.getRequestHashMap().remove(DownloadItemData.f_LICENSE_FILE)
            End If
            Dim extraFilesObject As Object = Me.getRequestHashMap().[get](DownloadItemData.f_EXTRA_FILES)
            If HttpFileUploadUtil.getInstance().isValid(extraFilesObject) Then
                Dim fileItem As FileItem = CType(extraFilesObject, FileItem)
                Dim fileName As String = fileItem.getName()
                Dim size_ As Long = fileItem.getSize()
                HttpFileUploadUtil.log(fileItem)
                If JR.same(Me.isValid(fileName, size_), False) Then
                Else
                    Me.processFile(fileItem)
                    Me.unzip(fileItem)
                End If
            Else
                Me.getRequestHashMap().remove(DownloadItemData.f_EXTRA_FILES)
            End If
            Dim hashMap As HashMap = Me.getRequestHashMap()
            hashMap.put(Me.f_basicItemData.f_ID, Me.f_itemInterface.getId())
            Dim licenseObject As Object = hashMap.[get](DownloadItemData.f_LICENSE_FILE)
            If licenseObject IsNot Nothing Then
                hashMap.put(DownloadItemData.f_LICENSE_FILE, (CType(licenseObject, FileItem)).getName())
            Else
                hashMap.put(DownloadItemData.f_LICENSE_FILE, StringUtil.getInstance().f_EMPTY_STRING)
            End If
            Dim fileObject As Object = hashMap.[get](DownloadItemData.f_FILE)
            If fileObject IsNot Nothing Then
                hashMap.put(DownloadItemData.f_FILE, (CType(fileObject, FileItem)).getName())
            Else
                hashMap.put(DownloadItemData.f_FILE, StringUtil.getInstance().f_EMPTY_STRING)
            End If
            Me.f_downloadableItem = New DownloadableItem(hashMap)
            Dim downloadableItemValidation_ As DownloadableItemValidation = New DownloadableItemValidation(Me.f_downloadableItem)
            If JR.same(downloadableItemValidation_.isValid(), False) Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                    Me.f_logUtil.putF("DownloadableItem is not valid", Me, Me.f_commonStrings.f_IS_VALID)
                End If
                Return False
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
            If StringValidationUtil.getInstance().isEmpty(command) OrElse ((JString.compareTo(command, AddFileValidationView.f_ADDPRODUCT) <> 0) AndAlso (JString.compareTo(command, AddFileValidationView.f_ADDANOTHERDOWNLOADABLE) <> 0)) Then
                Return StringUtil.getInstance().f_EMPTY_STRING
            End If
            If Me.f_itemInterface Is Nothing Then
                Dim ITEM_NOT_FOUND As String = "Item Does Not Exist"
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                    Me.f_logUtil.putF(ITEM_NOT_FOUND, Me, "validationInfo()")
                End If
                Return ITEM_NOT_FOUND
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
                stringBuffer.append(" does not exist.")
                stringBuffer.append("<br />")
            End If
            Dim downloadableFileObject As Object = Me.getRequestHashMap().[get](DownloadItemData.f_FILE)
            If HttpFileUploadUtil.getInstance().isValid(downloadableFileObject) Then
                Dim fileItem As FileItem = CType(downloadableFileObject, FileItem)
                Dim fileName As String = fileItem.getName()
                Dim size_ As Long = fileItem.getSize()
                Me.validationInfo(stringBuffer, fileName, size_)
            Else
                stringBuffer.append("Download File Missing")
                stringBuffer.append("<br/>")
            End If
            Dim licenseFileObject As Object = Me.getRequestHashMap().[get](DownloadItemData.f_LICENSE_FILE)
            If HttpFileUploadUtil.getInstance().isValid(licenseFileObject) Then
                Dim fileItem As FileItem = CType(licenseFileObject, FileItem)
                Dim fileName As String = fileItem.getName()
                Dim size_ As Long = fileItem.getSize()
                Me.validationInfo(stringBuffer, fileName, size_)
            Else
            End If
            Dim extraFilesObject As Object = Me.getRequestHashMap().[get](DownloadItemData.f_EXTRA_FILES)
            If HttpFileUploadUtil.getInstance().isValid(extraFilesObject) Then
                Dim fileItem As FileItem = CType(extraFilesObject, FileItem)
                Dim fileName As String = fileItem.getName()
                Dim size_ As Long = fileItem.getSize()
                Me.validationInfo(stringBuffer, fileName, size_)
            Else
            End If
            If Me.f_downloadableItem IsNot Nothing Then
                Dim downloadableItemValidation_ As DownloadableItemValidation = New DownloadableItemValidation(Me.f_downloadableItem)
                If JR.same(downloadableItemValidation_.isValid(), False) Then
                    Dim log As String = downloadableItemValidation_.validationInfo()
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                        Me.f_logUtil.putF(log, Me, Me.f_commonStrings.f_IS_VALID)
                    End If
                    stringBuffer.append(log)
                    stringBuffer.append("<br/>")
                End If
            End If
            Return JR.toString(stringBuffer)
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                Me.f_logUtil.put("Failed to generate validation error info", Me, "validationInfo()", e)
            End If
            Return "Error Getting Validation Info"
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function isValid(ByVal fileName As String, ByVal size_ As Long) As Object
        Dim fileData_ As FileData = FileData.getInstance()
        If size_ > fileData_.f_MINDOWNLOADABLEFILESIZE Then
            If size_ < fileData_.f_MAXDOWNLOADABLEFILESIZE Then
                If Not (StringValidationUtil.getInstance().isValidRequired(fileName, fileData_.f_MINLEN, fileData_.f_MAXLEN)) Then
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                        Dim stringBuffer As StringMaker = New StringMaker()
                        stringBuffer.append("File name is not valid: ")
                        stringBuffer.append(fileName)
                        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_commonStrings.f_IS_VALID)
                    End If
                    Return False
                Else
                End If
            Else
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                    Dim stringBuffer As StringMaker = New StringMaker()
                    stringBuffer.append("File Size To Large: ")
                    stringBuffer.appendlong(size_)
                    stringBuffer.append(">")
                    stringBuffer.appendint(fileData_.f_MAXDOWNLOADABLEFILESIZE)
                    Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_commonStrings.f_IS_VALID)
                End If
                Return False
            End If
        Else
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append("File Size To Small: ")
                stringBuffer.appendlong(size_)
                stringBuffer.append(">")
                stringBuffer.appendint(fileData_.f_MINDOWNLOADABLEFILESIZE)
                Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_commonStrings.f_IS_VALID)
            End If
            Return False
        End If
        Return True
        End Function
    

        Public Overloads Sub validationInfo(ByVal stringBuffer As StringMaker, ByVal fileName As String, ByVal size_ As Long)
        Dim fileData_ As FileData = FileData.getInstance()
        If size_ > fileData_.f_MINDOWNLOADABLEFILESIZE Then
            If size_ < fileData_.f_MAXDOWNLOADABLEFILESIZE Then
                If Not (StringValidationUtil.getInstance().isValidRequired(fileName, fileData_.f_MINLEN, fileData_.f_MAXLEN)) Then
                    stringBuffer.append("File Name must be more than ")
                    stringBuffer.appendint(fileData_.f_MINLEN)
                    stringBuffer.append(" and less than ")
                    stringBuffer.appendint(fileData_.f_MAXLEN)
                    stringBuffer.append(" characters in length: ")
                    stringBuffer.append(fileName)
                    stringBuffer.append("<br/>")
                Else
                End If
            Else
                stringBuffer.append("File Is Not The Right Size. ")
                stringBuffer.appendint(fileData_.f_MINDOWNLOADABLEFILESIZE)
                stringBuffer.append("< >")
                stringBuffer.appendint(fileData_.f_MAXDOWNLOADABLEFILESIZE)
                stringBuffer.append("<br/>")
            End If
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

