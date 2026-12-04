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

    Public Class InputAutomationModuleOSGIServiceVisitor
        Implements OSGIServiceVisitorInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings

        Private Sub jfields_InputAutomationModuleOSGIServiceVisitor()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_InputAutomationModuleOSGIServiceVisitor()
        End Sub
    

        Public Overridable Overloads Function visit(ByVal anyType As Object) As Object
        Return Me.visit(CType(anyType, OSGIServiceInterface))
        End Function
    

        Public Overridable Overloads Function visit(ByVal osgiServiceInterface_ As OSGIServiceInterface) As Object
        Try
            Dim inputAutomationModuleService_ As InputAutomationModuleService = CType(osgiServiceInterface_, InputAutomationModuleService)
            Dim inputAutomationModuleInterfaceArray As InputAutomationModuleFactoryInterface() = inputAutomationModuleService_.getInputAutomationModuleInterfaceArray()
            If True Then
            Dim index As Integer = 0
            Do While index < inputAutomationModuleInterfaceArray.Length
                InputAutomationJFrame.getInstance().onAdd(InputAutomationConfigurationUtil.getChangeEvent(inputAutomationModuleInterfaceArray(index)))
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            Return True
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "visit", e)
            Return False
            Else
                Throw
            End If
        End Try
        End Function

        Private Function jimpl_OSGIServiceVisitorInterface_visit_1(ByVal jp0 As OSGIServiceInterface) As Object Implements OSGIServiceVisitorInterface.visit
            Return Me.visit(jp0)
        End Function

        Private Function jimpl_VisitorInterface_visit_1(ByVal jp0 As Object) As Object Implements VisitorInterface.visit
            Return Me.visit(jp0)
        End Function
    End Class

End Namespace

