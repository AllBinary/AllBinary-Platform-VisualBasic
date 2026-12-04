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

    Public Class TransformInfoObjectFactory
        Public f_logUtil As LogUtil
        Public Shared f_instance As TransformInfoObjectFactory

        Shared Sub New()
            TransformInfoObjectFactory.f_instance = New TransformInfoObjectFactory()
        End Sub

        Private Sub jfields_TransformInfoObjectFactory()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As TransformInfoObjectFactory
        Return TransformInfoObjectFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_TransformInfoObjectFactory()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal abeClientInformation As AbeClientInformationInterface, ByVal transformInfoInterface_ As TransformInfoInterface) As TransformInterface
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORY) Then
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                Me.f_logUtil.putF("Creating View: " & JR.str(transformInfoInterface_.getName()), Me, commonStrings_.f_GET_INSTANCE)
            End If
            Dim params As Object() = New Object((1) - 1) {}
            Dim classes As String() = New String((1) - 1) {}
            classes(0) = "TransformInfoInterface"
            params(0) = CObj(transformInfoInterface_)
            Dim anyType As TransformInterface = CType(AbeFactory.getInstance().getInstance(abeClientInformation, transformInfoInterface_.getObjectFile(), classes, params), TransformInterface)
            If anyType Is Nothing Then
                If transformInfoInterface_ IsNot Nothing Then
                    Dim stringBuffer As StringMaker = New StringMaker()
                    stringBuffer.append(("" & ChrW(10) & "No Such View Name: "))
                    stringBuffer.append(transformInfoInterface_.getName())
                    stringBuffer.append(("" & ChrW(10) & "No Such View Object: "))
                    stringBuffer.append(transformInfoInterface_.getObjectFile())
                    Throw JR.toThrow(New JException(JR.toString(stringBuffer)))
                Else
                    Throw JR.toThrow(New JException("No Such View Object since transformInfo is null"))
                End If
            End If
            Return anyType
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is LicensingException Then
                Dim e As LicensingException = jt1
            Dim [error] As String = "Failed To Get Instance: "
            If transformInfoInterface_ IsNot Nothing Then
                [error] = JR.str([error]) & JR.str(transformInfoInterface_.getName())
            End If
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORYERROR) Then
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                Me.f_logUtil.put([error], Me, commonStrings_.f_GET_INSTANCE, e)
            End If
            Throw JR.toThrow(e)
            ElseIf TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim [error] As String = "Failed To Get Instance: "
            If transformInfoInterface_ IsNot Nothing Then
                [error] = JR.str([error]) & JR.str(transformInfoInterface_.getName())
            End If
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERFACTORYERROR) Then
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                Me.f_logUtil.put([error], Me, commonStrings_.f_GET_INSTANCE, e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

