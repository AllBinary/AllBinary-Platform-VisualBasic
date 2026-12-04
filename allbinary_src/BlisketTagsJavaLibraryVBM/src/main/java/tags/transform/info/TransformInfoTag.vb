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

    Public Class TransformInfoTag
        Inherits ModifyTag
        Public f_logUtil As LogUtil
        Public f_name As String
        Public f_storeName As String
        Public f_objectFile As String
        Public f_anyType As String
        Public f_objectConfigFile As String
        Public f_objectConfig As String
        Public f_templateFile As String
        Public f_template As String
        Public f_dataFile As String
        Public f_data As String
        Public f_type As String

        Private Sub jfields_TransformInfoTag()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            MyBase.New(New TransformInfoRequestHelperFactory())
            Me.jfields_TransformInfoTag()
        
        End Sub
    

        Public Sub New(ByVal tagHelperFactoryInterface_ As TagHelperFactoryInterface)
            MyBase.New(tagHelperFactoryInterface_)
            Me.jfields_TransformInfoTag()
        
        End Sub
    

        Public Overridable Overloads Sub setName(ByVal value As String)
        Me.f_name = value
        Me.getPropertiesHashMap().put(TransformInfoData.getInstance().f_NAME, Me.f_name)
        End Sub
    

        Public Overridable Overloads Sub setStoreName(ByVal value As String)
        Me.f_storeName = value
        Me.getPropertiesHashMap().put(StoreFrontData.getInstance().f_NAME, Me.f_storeName)
        End Sub
    

        Public Overridable Overloads Sub setObjectFile(ByVal value As String)
        Me.f_objectFile = value
        Me.getPropertiesHashMap().put(TransformInfoData.getInstance().f_OBJECTFILENAME, Me.f_objectFile)
        End Sub
    

        Public Overridable Overloads Sub setObject(ByVal value As String)
        Me.f_anyType = value
        Me.getPropertiesHashMap().put(TransformInfoData.getInstance().f_OBJECT, Me.f_anyType)
        End Sub
    

        Public Overridable Overloads Sub setTemplateFile(ByVal value As String)
        Me.f_templateFile = value
        Me.getPropertiesHashMap().put(TransformInfoData.getInstance().f_TEMPLATEFILENAME, Me.f_templateFile)
        End Sub
    

        Public Overridable Overloads Sub setTemplate(ByVal value As String)
        Me.f_template = value
        Me.getPropertiesHashMap().put(TransformInfoData.getInstance().f_TEMPLATE, Me.f_template)
        End Sub
    

        Public Overridable Overloads Sub setDataFile(ByVal value As String)
        Me.f_dataFile = value
        Me.getPropertiesHashMap().put(TransformInfoData.getInstance().f_DATAFILENAME, Me.f_dataFile)
        End Sub
    

        Public Overridable Overloads Sub setData(ByVal value As String)
        Me.f_data = value
        Me.getPropertiesHashMap().put(TransformInfoData.getInstance().f_DATA, Me.f_data)
        End Sub
    

        Public Overridable Overloads Sub setObjectConfigFile(ByVal value As String)
        Me.f_objectConfigFile = value
        Me.getPropertiesHashMap().put(TransformInfoData.getInstance().f_OBJECTCONFIGFILENAME, Me.f_objectConfigFile)
        End Sub
    

        Public Overridable Overloads Sub setObjectConfig(ByVal value As String)
        Me.f_objectConfig = value
        Me.getPropertiesHashMap().put(TransformInfoData.getInstance().f_OBJECTCONFIG, Me.f_objectConfig)
        End Sub
    

        Public Overridable Overloads Sub setType(ByVal value As String)
        Me.f_type = value
        Me.getPropertiesHashMap().put(OutputTypeData.getInstance().f_NAME, Me.f_type)
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
            Me.f_logUtil.putF("TransformInfoTag type set: " & JR.str(Me.f_type), Me, "setType")
        End If
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overridable Overloads Function getObjectFile() As String
        Return Me.f_objectFile
        End Function
    

        Public Overloads Overrides Function doStartTag() As Integer
        Try
            Return MyBase.doStartTag()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            AbResponseHandler.sendJspTagRedirect(Me.f_pageContext, e)
            Return TransformInfoTag.f_SKIP_BODY
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

