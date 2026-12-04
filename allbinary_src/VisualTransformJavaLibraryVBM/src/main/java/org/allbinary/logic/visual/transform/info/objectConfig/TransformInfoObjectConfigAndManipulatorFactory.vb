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

    Public Class TransformInfoObjectConfigAndManipulatorFactory
        Inherits TransformInfoObjectConfigAndManipulatorFactoryBase
        Public f_logUtil As LogUtil
        Public Shared f_instance As TransformInfoObjectConfigAndManipulatorFactory

        Shared Sub New()
            TransformInfoObjectConfigAndManipulatorFactory.f_instance = New TransformInfoObjectConfigAndManipulatorFactory()
        End Sub

        Private Sub jfields_TransformInfoObjectConfigAndManipulatorFactory()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As TransformInfoObjectConfigAndManipulatorFactory
        Return TransformInfoObjectConfigAndManipulatorFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_TransformInfoObjectConfigAndManipulatorFactory()
        End Sub
    

        Public Overloads Overrides Function getInstance(ByVal abeClientInformation As AbeClientInformationInterface, ByVal transformInfoInterface_ As TransformInfoInterface, ByVal objectConfigFileAbPath As AbPath) As TransformInfoObjectConfigInterface
        Try
            Dim data As String = New CryptFileReader(TransformInfoObjectConfigData.getInstance().f_UNCRYPTED_EXTENSION, TransformInfoObjectConfigData.getInstance().f_ENCRYPTED_EXTENSION).[get](objectConfigFileAbPath)
            Return Me.getInstance(abeClientInformation, transformInfoInterface_, DomDocumentHelper.create(data))
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                Me.f_logUtil.put("Could Not Load Object Config", TransformInfoObjectConfigAndManipulatorFactory.getInstance(), Me.f_commonStrings.f_GET_INSTANCE, e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function getInstance(ByVal abeClientInformation As AbeClientInformationInterface, ByVal transformInfoInterface_ As TransformInfoInterface) As TransformInfoObjectConfigInterface
        Try
            Dim stringValidationUtil_ As StringValidationUtil = StringValidationUtil.getInstance()
            If (transformInfoInterface_ IsNot Nothing) AndAlso (Not (stringValidationUtil_.isEmpty(transformInfoInterface_.getStoreName()))) Then
                Return CType(New GenericStoreTransformInfoObjectConfig(abeClientInformation, transformInfoInterface_), TransformInfoObjectConfigInterface)
            Else
                Return CType(New TransformInfoObjectConfig(transformInfoInterface_), TransformInfoObjectConfigInterface)
            End If
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Dim [error] As String = "Failed To Get Instance: "
            If transformInfoInterface_ IsNot Nothing Then
                [error] = JR.str([error]) & JR.str(transformInfoInterface_.getName())
            End If
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORYERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, TransformInfoObjectConfigAndManipulatorFactory.getInstance(), Me.f_commonStrings.f_GET_INSTANCE, e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function getInstance(ByVal abeClientInformation As AbeClientInformationInterface, ByVal transformInfoInterface_ As TransformInfoInterface, ByVal document_ As Document) As TransformInfoObjectConfigInterface
        Try
            Dim stringValidationUtil_ As StringValidationUtil = StringValidationUtil.getInstance()
            If (transformInfoInterface_ IsNot Nothing) AndAlso (Not (stringValidationUtil_.isEmpty(transformInfoInterface_.getStoreName()))) Then
                Return CType(New GenericStoreTransformInfoObjectConfig(abeClientInformation, transformInfoInterface_, document_), TransformInfoObjectConfigInterface)
            Else
                Return CType(New TransformInfoObjectConfig(transformInfoInterface_, document_), TransformInfoObjectConfigInterface)
            End If
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Dim [error] As String = "Failed To Get Instance: "
            If transformInfoInterface_ IsNot Nothing Then
                [error] = JR.str([error]) & JR.str(transformInfoInterface_.getName())
            End If
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORYERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, TransformInfoObjectConfigAndManipulatorFactory.getInstance(), "getInstance(document)", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

