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

    Public Class TransformGeneratorUtil
        Public f_logUtil As LogUtil
        Public Shared f_instance As TransformGeneratorUtil

        Shared Sub New()
            TransformGeneratorUtil.f_instance = New TransformGeneratorUtil()
        End Sub

        Private Sub jfields_TransformGeneratorUtil()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As TransformGeneratorUtil
        Return TransformGeneratorUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_TransformGeneratorUtil()
        End Sub
    

        Public Overridable Overloads Sub generate(ByVal abeClientInformation As AbeClientInformationInterface, ByVal transformInfoInterface_ As TransformInfoInterface, ByVal ownerTransformInfoInterface As TransformInfoInterface)
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("Generating View: " & JR.str(transformInfoInterface_.getName()), Me, "generate()")
            End If
            Dim componentInterface As TransformInterface = TransformFactory.getInstance().getInstance(abeClientInformation, transformInfoInterface_.getName(), ownerTransformInfoInterface)
            Dim result As String = componentInterface.view()
            Dim httpTransformInfoInterface As TransformInfoHttpInterface = CType(componentInterface.getTransformInfoInterface(), TransformInfoHttpInterface)
            Dim inputOutputTypeData_ As InputOutputTypeData = InputOutputTypeData.getInstance()
            If JString.indexOf(result, "<HTML>") >= 0 Then
                httpTransformInfoInterface.getPropertiesHashMap().put(inputOutputTypeData_.f_NAME, inputOutputTypeData_.f_DEFAULT)
            Else
                httpTransformInfoInterface.getPropertiesHashMap().put(inputOutputTypeData_.f_NAME, inputOutputTypeData_.f_DEFAULT_FRAGMENT)
            End If
            Call New StoreFileGenerator(componentInterface.getTransformInfoInterface()).process(result)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put("Failed to generate a view", Me, "generate()", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub generate(ByVal abeClientInformation As AbeClientInformationInterface, ByVal transformInfoDomNode_ As TransformInfoDomNode, ByVal ownerTransformInfoInterface As TransformInfoInterface)
        Me.generate(abeClientInformation, transformInfoDomNode_.getTransformInfoInterface(), ownerTransformInfoInterface)
        End Sub
    End Class

End Namespace

