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

    Public Class DownloadableInventoryItemView
        Inherits HttpStoreComponentView
        Implements RequestMapInterface
        Public f_logUtil As LogUtil
        Public f_basicItemData As BasicItemData
        Public f_request As HttpServletRequest
        Public f_id As String
        Public f_itemInterface As ItemInterface
        Public f_downloadableItem As DownloadableItem
        Public f_requestHashMap As HashMap
        Public Shared f_TYPE_ID As Integer

        Shared Sub New()
            DownloadableInventoryItemView.f_TYPE_ID = 11
        End Sub

        Private Sub jfields_DownloadableInventoryItemView()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_basicItemData = BasicItemData.getInstance()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface)
            MyBase.New(transformInfoInterface_)
            Me.jfields_DownloadableInventoryItemView()
        
        Me.f_request = CType(Me.getPageContext().getRequest(), HttpServletRequest)
        Me.getFormData()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface, ByVal empty As String)
            MyBase.New(transformInfoInterface_)
            Me.jfields_DownloadableInventoryItemView()
        
        Me.f_request = CType(Me.getPageContext().getRequest(), HttpServletRequest)
        End Sub
    

        Public Overloads Overrides Function getTypeId() As Integer
        Return DownloadableInventoryItemView.f_TYPE_ID
        End Function
    

        Public Overloads Sub getFormData()
        Me.setRequestHashMap(New MultipartRequestParams(Me.f_request).toHashMap())
        Me.f_id = CType(Me.getRequestHashMap().[get](Me.f_basicItemData.f_ID), String)
        End Sub
    

        Public Overridable Overloads Sub addDomNodeInterfaces()
        Dim vector_ As BasicArrayList = New BasicArrayListD()
        If Me.f_downloadableItem IsNot Nothing Then
            vector_.add(New DownloadableItemView(Me.f_downloadableItem))
        End If
        Me.addDomNodeInterface(New BasicItemView(Me.f_itemInterface, vector_))
        End Sub
    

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
    

        Public Overridable Overloads Sub processFile(ByVal fileItem As FileItem)
        Dim fileName As String = fileItem.getName()
        Dim fullPath As String = Me.getItemFilePath()
        Dim itemResourceFile As AbFile = AbFile.createAbFile(fullPath)
        itemResourceFile.mkdir()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(fullPath)
        stringBuffer.append(fileName)
        Me.f_logUtil.putF("FileName: " & JR.str(fileName), Me, "processFile()")
        Dim file_ As AbFile = AbFile.createAbFile(JR.toString(stringBuffer))
        Me.f_logUtil.putF(file_.getPath(), Me, "processFiles()")
        file_.createNewFile()
        Dim byteArray As SByte() = fileItem.[get]()
        FileUtil.getInstance().write(New ByteArrayInputStream(byteArray), file_)
        End Sub
    

        Public Overridable Overloads Sub unzip(ByVal fileItem As FileItem)
        Dim fileName As String = fileItem.getName()
        Dim fullPath As String = Me.getItemFilePath()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(fullPath)
        stringBuffer.append(fileName)
        Me.f_logUtil.putF("FileName: " & JR.str(fileName), Me, "unzip()")
        Dim file_ As AbFile = AbFile.createAbFile(JR.toString(stringBuffer))
        Me.f_logUtil.putF(file_.getPath(), Me, "unzip()")
        ZipFileUtil.getInstance().unzip(fullPath, file_, fileName)
        End Sub
    

        Public Overloads Function getItemFilePath() As String
        Dim storeFrontInterface_ As StoreFrontInterface = StoreFrontFactory.getInstance(Me.getWeblisketSession().getStoreName())
        Dim filePathData_ As FilePathData = FilePathData.getInstance()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(URLGLOBALS.getWebappPath())
        stringBuffer.append(storeFrontInterface_.getCurrentHostNamePath())
        stringBuffer.append(Me.f_itemInterface.getCategory())
        stringBuffer.appendchar(filePathData_.f_SEPARATORCHAR)
        stringBuffer.append(Me.f_itemInterface.getId())
        stringBuffer.appendchar(filePathData_.f_SEPARATORCHAR)
        stringBuffer.append(Me.f_downloadableItem.getId())
        stringBuffer.appendchar(filePathData_.f_SEPARATORCHAR)
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overloads Sub setRequestHashMap(ByVal requestHashMap As HashMap)
        Me.f_requestHashMap = requestHashMap
        End Sub
    

        Public Overridable Overloads Function getRequestHashMap() As HashMap
        Return Me.f_requestHashMap
        End Function
    

        Public Overridable Overloads Function getDownloadableItem() As DownloadableItem
        Return Me.f_downloadableItem
        End Function

        Private Function jimpl_RequestMapInterface_getRequestHashMap_1() As HashMap Implements RequestMapInterface.getRequestHashMap
            Return Me.getRequestHashMap()
        End Function
    End Class

End Namespace

