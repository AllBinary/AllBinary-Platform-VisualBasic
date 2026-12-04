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

    Public Class TransformFactory
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public Shared f_instance As TransformFactory

        Shared Sub New()
            TransformFactory.f_instance = New TransformFactory()
        End Sub

        Private Sub jfields_TransformFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As TransformFactory
        Return TransformFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_TransformFactory()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal abeClientInformation As AbeClientInformationInterface, ByVal viewName As String, ByVal ownerTransformInfoInterface As TransformInfoInterface) As TransformInterface
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORY) Then
                Me.f_logUtil.putF("Creating Transform: " & JR.str(viewName), Me, Me.f_commonStrings.f_GET_INSTANCE)
            End If
            Dim ownerTransformInfoHttpInterface As TransformInfoHttpInterface = CType(ownerTransformInfoInterface, TransformInfoHttpInterface)
            Dim transformInfoEntity_ As TransformInfoEntity = TransformInfoEntityBuilder.getInstance()
            Dim transformInfoInterface_ As TransformInfoInterface = transformInfoEntity_.[get](viewName, ownerTransformInfoHttpInterface.getPropertiesHashMap(), ownerTransformInfoHttpInterface.getPageContext())
            If transformInfoInterface_ Is Nothing Then
                Throw JR.toThrow(New JException("No Such View In DB: " & JR.str(viewName)))
            End If
            transformInfoInterface_.setChild()
            Dim anyType As Object = TransformInfoObjectFactory.getInstance().getInstance(abeClientInformation, transformInfoInterface_)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORY) Then
                Me.f_logUtil.putF("Created Transform: " & JR.str(viewName), Me, Me.f_commonStrings.f_GET_INSTANCE)
            End If
            Return CType(anyType, TransformInterface)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORYERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_GET_INSTANCE, e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getInstance(ByVal abeClientInformation As AbeClientInformationInterface, ByVal propertiesHashMap As HashMap, ByVal pageContext As PageContext) As TransformInterface
        Try
            Dim transformInfoData_ As TransformInfoData = TransformInfoData.getInstance()
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORY) Then
                Me.f_logUtil.putF("Creating Transform: " & JR.str(propertiesHashMap.[get](transformInfoData_.f_NAME)), Me, Me.f_commonStrings.f_GET_INSTANCE)
            End If
            Dim transformInfoEntity_ As TransformInfoEntity = TransformInfoEntityBuilder.getInstance()
            Dim transformInfoInterface_ As TransformInfoInterface = transformInfoEntity_.[get](CType(propertiesHashMap.[get](transformInfoData_.f_NAME), String), propertiesHashMap, pageContext)
            If transformInfoInterface_ IsNot Nothing Then
                transformInfoInterface_.override(propertiesHashMap)
            Else
                transformInfoInterface_ = CType(TransformInfoHttpFactory.getInstance(propertiesHashMap, pageContext), TransformInfoInterface)
            End If
            Dim anyType As Object = TransformInfoObjectFactory.getInstance().getInstance(abeClientInformation, transformInfoInterface_)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORY) Then
                Me.f_logUtil.putF("Created Transform: " & JR.str(propertiesHashMap.[get](transformInfoData_.f_NAME)), Me, Me.f_commonStrings.f_GET_INSTANCE)
            End If
            Return CType(anyType, TransformInterface)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORYERROR) Then
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append("Failed To Get Instance: ")
                stringBuffer.append(CType(propertiesHashMap.[get](TransformInfoData.getInstance().f_NAME), String))
                stringBuffer.append("->TransformFactory")
                Me.f_logUtil.put(JR.toString(stringBuffer), Me, Me.f_commonStrings.f_GET_INSTANCE, e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getInstance(ByVal abeClientInformation As AbeClientInformationInterface, ByVal transformInfoInterface_ As TransformInfoInterface) As TransformInterface
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORY) Then
                Me.f_logUtil.putF("Creating Transform: " & JR.str(transformInfoInterface_.getName()), Me, "getInstance(TransformInfoInterface)")
            End If
            Dim anyType As Object = TransformInfoObjectFactory.getInstance().getInstance(abeClientInformation, transformInfoInterface_)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORY) Then
                Me.f_logUtil.putF("Created Transform: " & JR.str(transformInfoInterface_.getName()), Me, "getInstance(TransformInfoInterface)")
            End If
            Return CType(anyType, TransformInterface)
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORYERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "getInstance(TransformInfoInterface)", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

