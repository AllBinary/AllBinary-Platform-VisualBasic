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

    Public Class UpdateFileValidationView
        Inherits InventoryItemView
        Implements ValidationComponentInterface
        Public f_logUtil As LogUtil
        Public Shared f_UPDATEPRODUCT As String

        Shared Sub New()
            UpdateFileValidationView.f_UPDATEPRODUCT = CommonStrings.getInstance().f_UPDATE
        End Sub

        Private Sub jfields_UpdateFileValidationView()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface)
            MyBase.New(transformInfoInterface_)
            Me.jfields_UpdateFileValidationView()
        
        End Sub
    

        Public Overridable Overloads Function isValid() As Object
        Try
            Dim command As String = CType(Me.getRequestHashMap().[get](GLOBALS2.f_ADMINCOMMAND), String)
            If (command Is Nothing) OrElse (JString.compareTo(command, UpdateFileValidationView.f_UPDATEPRODUCT) <> 0) Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                    Me.f_logUtil.putF("Invalid AdminCommand=" & JR.str(command), Me, Me.f_commonStrings.f_IS_VALID)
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
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append(URLGLOBALS.getWebappPath())
            stringBuffer.append(storeFrontInterface_.getCurrentHostNamePath())
            stringBuffer.append(Me.f_itemInterface.getCategory())
            Dim fullCategory As String = JR.toString(stringBuffer)
            Dim categoryFile As AbFile = AbFile.createAbFile(fullCategory)
            If Not (categoryFile.isDirectory()) Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                    Me.f_logUtil.putF("Category Does Not Exist: " & JR.str(fullCategory), Me, Me.f_commonStrings.f_IS_VALID)
                End If
                Return False
            End If
            Dim inventoryEntity_ As InventoryEntity = InventoryEntityFactory.getInstance().getInventoryEntityInstance()
            If inventoryEntity_.getItem(Me.f_itemInterface.getId()) Is Nothing Then
                Return False
            End If
            Dim anyType As Object = Me.getRequestHashMap().[get](Me.f_basicItemData.f_IMAGE)
            If HttpFileUploadUtil.getInstance().isValid(anyType) Then
                Dim fileItem As FileItem = CType(anyType, FileItem)
                Dim size As Long = fileItem.getSize()
                Dim fileName As String = fileItem.getName()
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
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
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
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim command As String = CType(Me.getRequestHashMap().[get](GLOBALS2.f_ADMINCOMMAND), String)
        If (command Is Nothing) OrElse (JString.compareTo(command, UpdateFileValidationView.f_UPDATEPRODUCT) <> 0) Then
            Return CommonSeps.getInstance().f_SPACE
        End If
        stringBuffer.append(New BasicItemValidation(Me.f_itemInterface).validationInfo())
        Dim storeFrontInterface_ As StoreFrontInterface = StoreFrontFactory.getInstance(Me.getWeblisketSession().getStoreName())
        Dim fullCategory As String = JR.str(CType(URLGLOBALS.getWebappPath(), String)) & JR.str(storeFrontInterface_.getCurrentHostNamePath()) & JR.str(Me.f_itemInterface.getCategory())
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("Category: " & JR.str(fullCategory), Me, "validationInfo()")
        End If
        Try
            If InventoryEntityFactory.getInstance().getInventoryEntityInstance().getItem(Me.f_itemInterface.getId()) Is Nothing Then
                stringBuffer.append("Item does not exist.<br>")
            End If
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is MoneyException Then
                Dim e As MoneyException = jt2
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
            Dim size As Long = fileItem.getSize()
            Dim fileName As String = fileItem.getName()
            Dim fileItemFieldName As String = fileItem.getFieldName()
            Me.validationInfo(stringBuffer, fileName, fileItemFieldName, size)
        End If
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overloads Function isValid(ByVal fileName As String, ByVal size As Long) As Object
        Dim fileData_ As FileData = FileData.getInstance()
        If size > fileData_.f_MINIMAGEFILESIZE Then
            If size < fileData_.f_MAXIMAGEFILESIZE Then
                If Not (StringValidationUtil.getInstance().isValidRequired(fileName, fileData_.f_MINLEN, fileData_.f_MAXLEN)) Then
                    Return False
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
                        stringBuffer.append("and <")
                        stringBuffer.appendint(fileData_.f_MAXLEN)
                        stringBuffer.append("<br />")
                    End If
                Else
                    stringBuffer.append("Image File Is Not The Right Size. ")
                    stringBuffer.appendint(fileData_.f_MINIMAGEFILESIZE)
                    stringBuffer.append("< > ")
                    stringBuffer.appendint(fileData_.f_MAXIMAGEFILESIZE)
                    stringBuffer.append("<br />")
                End If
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

