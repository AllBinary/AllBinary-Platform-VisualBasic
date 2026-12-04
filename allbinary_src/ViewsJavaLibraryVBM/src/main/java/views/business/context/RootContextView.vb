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

    Public Class RootContextView
        Inherits HttpStoreComponentView
        Implements TransformTemplateInterface
        Public f_logUtil As LogUtil

        Private Sub jfields_RootContextView()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface)
            MyBase.New(transformInfoInterface_)
            Me.jfields_RootContextView()
        
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Me.f_logUtil.putF("View Name: " & JR.str(transformInfoInterface_.getName()), Me, "RootContextView()")
        End If
        End Sub
    

        Public Overloads Overrides Function view() As String
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("View Name: " & JR.str(Me.getTransformInfoInterface().getName()), Me, "view()")
            End If
            Dim viewName As String = Me.getName()
            Dim componentInterface As TransformInterface = TransformFactory.getInstance().getInstance(Me.f_abeClientInformation, viewName, Me.getTransformInfoInterface())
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
    

        Public Overridable Overloads Function getName() As String
        Try
            Dim objectConfig As NoTemplateTransformInfoObjectConfig = New NoTemplateTransformInfoObjectConfig(Me.getTransformInfoInterface(), Me.getTransformInfoInterface().getObjectConfigInterface().toXmlDoc())
            Dim componentsVector As BasicArrayList = objectConfig.getTransforms()
            If componentsVector.size() = 0 Then
                Throw JR.toThrow(New JException("Template View Not Set - No Components"))
            End If
            If componentsVector.size() > 1 Then
                Throw JR.toThrow(New JException("To Many Root Template Views: " & JR.str(componentsVector.size())))
            End If
            Dim transformInfoInterface_ As TransformInfo = CType(componentsVector.[get](0), TransformInfo)
            Dim viewName As String = transformInfoInterface_.getName()
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("Root Template With View Name: " & JR.str(viewName), Me, "getName()")
            End If
            If StringValidationUtil.getInstance().isEmpty(viewName) Then
                Throw JR.toThrow(New JException("Template View Not Set - No View Name"))
            End If
            Return viewName
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "getName()", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function

        Private Function jimpl_TransformTemplateInterface_getName_1() As String Implements TransformTemplateInterface.getName
            Return Me.getName()
        End Function
    End Class

End Namespace

