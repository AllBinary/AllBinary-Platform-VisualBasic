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

    Public Class TransformInfoObjectConfigNoManipulationFactory
        Public f_logUtil As LogUtil
        Public Shared f_instance As TransformInfoObjectConfigNoManipulationFactory

        Shared Sub New()
            TransformInfoObjectConfigNoManipulationFactory.f_instance = New TransformInfoObjectConfigNoManipulationFactory()
        End Sub

        Private Sub jfields_TransformInfoObjectConfigNoManipulationFactory()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As TransformInfoObjectConfigNoManipulationFactory
        Return TransformInfoObjectConfigNoManipulationFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_TransformInfoObjectConfigNoManipulationFactory()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal transformInfoInterface_ As TransformInfoInterface, ByVal objectConfigFileAbPath As AbPath) As TransformInfoObjectConfigInterface
        Try
            Dim transformInfoObjectConfigData_ As TransformInfoObjectConfigData = TransformInfoObjectConfigData.getInstance()
            Dim data As String = New CryptFileReader(transformInfoObjectConfigData_.f_UNCRYPTED_EXTENSION, transformInfoObjectConfigData_.getInstance().f_ENCRYPTED_EXTENSION).[get](objectConfigFileAbPath)
            Return New TransformInfoObjectConfig(transformInfoInterface_, DomDocumentHelper.create(data))
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                Me.f_logUtil.put("Could Not Load Object Config", Me, commonStrings_.f_GET_INSTANCE, e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

