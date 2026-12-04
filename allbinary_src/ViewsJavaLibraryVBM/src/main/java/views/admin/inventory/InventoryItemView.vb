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

    Public Class InventoryItemView
        Inherits HttpStoreComponentView
        Implements RequestMapInterface
        Public f_logUtil As LogUtil
        Public f_basicItemData As BasicItemData
        Public f_request As HttpServletRequest
        Public f_imageFileName As String
        Public f_mediaData As MediaData
        Public f_itemInterface As ItemInterface
        Public f_downloadableItemVector As BasicArrayList
        Public f_requestHashMap As HashMap
        Public Shared f_TYPE_ID As Integer

        Shared Sub New()
            InventoryItemView.f_TYPE_ID = 10
        End Sub

        Private Sub jfields_InventoryItemView()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_basicItemData = BasicItemData.getInstance()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface)
            MyBase.New(transformInfoInterface_)
            Me.jfields_InventoryItemView()
        
        Me.f_request = CType(Me.getPageContext().getRequest(), HttpServletRequest)
        Me.getFormData()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface, ByVal empty As String)
            MyBase.New(transformInfoInterface_)
            Me.jfields_InventoryItemView()
        
        Me.f_request = CType(Me.getPageContext().getRequest(), HttpServletRequest)
        End Sub
    

        Public Overloads Overrides Function getTypeId() As Integer
        Return InventoryItemView.f_TYPE_ID
        End Function
    

        Public Overloads Sub getFormData()
        Me.setRequestHashMap(New MultipartRequestParams(Me.f_request).toHashMap())
        Dim imageFileItemObject As Object = Me.getRequestHashMap().[get](Me.f_basicItemData.f_IMAGE)
        If HttpFileUploadUtil.getInstance().isValid(imageFileItemObject) Then
            Dim fileItem As FileItem = CType(imageFileItemObject, FileItem)
            If (fileItem IsNot Nothing) AndAlso (fileItem.getSize() > 1) Then
                Me.f_imageFileName = HttpRequestUtil.getInstance().generateFileName(fileItem.getName())
                Dim pathData As AbPathData = AbPathData.getInstance()
                Dim pathUtil_ As PathUtil = PathUtil.getInstance()
                Me.f_mediaData = MediaData.[get](pathData.getExtension(Me.f_imageFileName))
                Me.f_imageFileName = pathUtil_.getWithoutExtension(Me.f_imageFileName)
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                    Dim stringBuffer As StringMaker = New StringMaker()
                    stringBuffer.append("Uploaded File Data: ")
                    stringBuffer.append(Me.f_imageFileName)
                    stringBuffer.append(" Extension: ")
                    stringBuffer.append(Me.f_mediaData.getName())
                    Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "getFormData()")
                End If
            End If
        End If
        Me.f_itemInterface = CType(New BasicItem(Me.getRequestHashMap()), ItemInterface)
        End Sub
    

        Public Overridable Overloads Sub addDomNodeInterfaces()
        Dim vector_ As BasicArrayList = New BasicArrayListD()
        Dim downloadableItem_ As DownloadableItem = Nothing
        Dim size As Integer = Me.f_downloadableItemVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            downloadableItem_ = CType(Me.f_downloadableItemVector.[get](index), DownloadableItem)
            vector_.add(New DownloadableItemView(downloadableItem_))
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Me.addDomNodeInterface(New BasicItemView(Me.f_itemInterface, vector_))
        End Sub
    

        Public Overridable Overloads Function getItemInterface() As ItemInterface
        Return Me.f_itemInterface
        End Function
    

        Public Overloads Overrides Function view() As String
        Try
            Me.addDomNodeInterfaces()
            Return MyBase.view()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "view()", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Sub processImageFiles()
        Dim [set] As [Set] = Me.getRequestHashMap().keySet()
        Dim fieldNameArray As Object() = [set].toArray()
        Dim size As Integer = fieldNameArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim fieldName As String = CType(fieldNameArray(index), String)
            If JString.compareTo(fieldName, Me.f_basicItemData.f_IMAGE) = 0 Then
                Dim storeFrontInterface_ As StoreFrontInterface = StoreFrontFactory.getInstance(Me.getWeblisketSession().getStoreName())
                Dim inventoryUploadMediaUtil_ As InventoryUploadMediaUtil = New InventoryUploadMediaUtil(storeFrontInterface_, Me.f_itemInterface)
                Dim fileItem As FileItem = CType(Me.getRequestHashMap().[get](Me.f_basicItemData.f_IMAGE), FileItem)
                Me.f_itemInterface = inventoryUploadMediaUtil_.saveFiles(fileItem.[get](), Me.f_imageFileName, Me.f_mediaData)
            End If
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Overloads Sub setRequestHashMap(ByVal requestHashMap As HashMap)
        Me.f_requestHashMap = requestHashMap
        End Sub
    

        Public Overridable Overloads Function getRequestHashMap() As HashMap
        Return Me.f_requestHashMap
        End Function

        Private Function jimpl_RequestMapInterface_getRequestHashMap_1() As HashMap Implements RequestMapInterface.getRequestHashMap
            Return Me.getRequestHashMap()
        End Function
    End Class

End Namespace

