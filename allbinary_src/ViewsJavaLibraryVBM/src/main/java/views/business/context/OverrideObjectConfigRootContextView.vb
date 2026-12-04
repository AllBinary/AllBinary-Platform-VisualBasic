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

    Public Class OverrideObjectConfigRootContextView
        Inherits HttpStoreComponentView
        Public f_logUtil As LogUtil

        Private Sub jfields_OverrideObjectConfigRootContextView()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface)
            MyBase.New(transformInfoInterface_)
            Me.jfields_OverrideObjectConfigRootContextView()
        
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("View Name: " & JR.str(transformInfoInterface_.getName()), Me, "OverrideObjectRootContextView()")
        End If
        End Sub
    

        Public Overloads Overrides Function view() As String
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("View Name: " & JR.str(Me.getTransformInfoInterface().getName()), Me, "view()")
            End If
            Dim rootTransformInfoInterface As TransformInfoInterface = CType(New TransformInfoHttp(CType(Me.getTransformInfoInterface(), TransformInfoHttp)), TransformInfoInterface)
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append(Me.getTransformInfoInterface().getStoreName())
            stringBuffer.append(CommonSeps.getInstance().f_SPACE)
            Dim nameStart As String = JR.toString(stringBuffer)
            If JString.indexOf(Me.getTransformInfoInterface().getName(), GeneratorTransformInfoData.f_NAME) > 0 Then
                rootTransformInfoInterface.setName(JR.str(nameStart) & JR.str(GeneratorTransformInfoData.f_NAME))
            ElseIf JString.indexOf(Me.getTransformInfoInterface().getName(), RootTransformInfoData.f_NAME) > 0 Then
                rootTransformInfoInterface.setName(JR.str(nameStart) & JR.str(RootTransformInfoData.f_NAME))
            Else
                Throw JR.toThrow(New JException("Override Currently Not Supported"))
            End If
            Dim overrideObjectConfigDocument As Document = Me.getTransformInfoInterface().getObjectConfigInterface().toXmlDoc()
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("Retrieved OverrideObjectConfig: " & JR.str(XmlDocumentHelper.toString(overrideObjectConfigDocument)), Me, "view()")
            End If
            Dim transformFactory_ As TransformFactory = TransformFactory.getInstance()
            Dim rootComponentInterface As TransformInterface = transformFactory_.getInstance(Me.f_abeClientInformation, rootTransformInfoInterface.getName(), rootTransformInfoInterface)
            Dim transformTemplateInterface_ As TransformTemplateInterface = CType(rootComponentInterface, TransformTemplateInterface)
            Dim componentInterface As TransformInterface = transformFactory_.getInstance(Me.f_abeClientInformation, transformTemplateInterface_.getName(), rootComponentInterface.getTransformInfoInterface())
            Dim transformInfoObjectConfigInterface_ As TransformInfoObjectConfigInterface = TransformInfoObjectConfigAndManipulatorFactory.getInstance().getInstance(Me.f_abeClientInformation, componentInterface.getTransformInfoInterface(), overrideObjectConfigDocument)
            componentInterface.getTransformInfoInterface().setObjectConfigInterface(transformInfoObjectConfigInterface_)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("Set OverrideObjectConfig: " & JR.str(JR.toString(componentInterface.getTransformInfoInterface().getObjectConfigInterface())), Me, "view()")
            End If
            Return componentInterface.view()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "view()", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

