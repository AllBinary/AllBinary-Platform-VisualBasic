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

    Public Class HttpFileUploadUtil
        Public f_logUtil As LogUtil
        Public Shared f_instance As HttpFileUploadUtil

        Shared Sub New()
            HttpFileUploadUtil.f_instance = New HttpFileUploadUtil()
        End Sub

        Private Sub jfields_HttpFileUploadUtil()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As HttpFileUploadUtil
        Return HttpFileUploadUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_HttpFileUploadUtil()
        End Sub
    

        Public Overridable Overloads Function isValid(ByVal anyType As Object) As Boolean
        If (anyType IsNot Nothing) AndAlso (Not ((TypeOf anyType Is String))) Then
            If TypeOf anyType Is FileItem Then
                Return True
            Else
                Throw JR.toThrow(New JException("Object Not Instance Of FileItem but is: " & JR.str(ClassUtil.viewAll(anyType, CommonSeps.getInstance().f_NEW_LINE))))
            End If
        End If
        Return False
        End Function
    

        Public Shared Overloads Sub log(ByVal fileItem As FileItemStream)
        Dim logUtil_ As LogUtil = LogUtil.getInstance()
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
        stringBuffer.append("FileItem Log:")
        stringBuffer.append(commonSeps_.f_NEW_LINE)
        stringBuffer.append("Content Type:")
        stringBuffer.append(fileItem.getContentType())
        stringBuffer.append(commonSeps_.f_NEW_LINE)
        stringBuffer.append("Field Name:")
        stringBuffer.append(fileItem.getFieldName())
        stringBuffer.append(commonSeps_.f_NEW_LINE)
        stringBuffer.append("Name:")
        stringBuffer.append(fileItem.getName())
        stringBuffer.append(commonSeps_.f_NEW_LINE)
        stringBuffer.append("Size:")
        stringBuffer.append(" Not Calculated Yet")
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTP) Then
            logUtil_.putF(JR.toString(stringBuffer), HttpFileUploadUtil.getInstance(), "log()")
        End If
        End Sub
    

        Public Shared Overloads Sub log(ByVal fileItem As FileItem)
        Dim logUtil_ As LogUtil = LogUtil.getInstance()
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
        stringBuffer.append("FileItem Log:")
        stringBuffer.append(commonSeps_.f_NEW_LINE)
        stringBuffer.append("Content Type:")
        stringBuffer.append(fileItem.getContentType())
        stringBuffer.append(commonSeps_.f_NEW_LINE)
        stringBuffer.append("Field Name:")
        stringBuffer.append(fileItem.getFieldName())
        stringBuffer.append(commonSeps_.f_NEW_LINE)
        stringBuffer.append("Name:")
        stringBuffer.append(fileItem.getName())
        stringBuffer.append(commonSeps_.f_NEW_LINE)
        stringBuffer.append("Size:")
        stringBuffer.appendlong(CLng(fileItem.getSize()))
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
            logUtil_.putF(JR.toString(stringBuffer), HttpFileUploadUtil.getInstance(), "log()")
        End If
        End Sub
    End Class

End Namespace

